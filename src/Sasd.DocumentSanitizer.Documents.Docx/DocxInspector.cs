using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;

namespace Sasd.DocumentSanitizer.Documents.Docx;

public sealed class DocxInspector
{
    private static readonly HashSet<string> TrackedChangeElements =
        new(StringComparer.Ordinal)
        {
            "ins",
            "del",
            "moveFrom",
            "moveTo"
        };

    private readonly DocxInspectionOptions _options;

    public DocxInspector(DocxInspectionOptions? options = null)
    {
        _options = options ?? new DocxInspectionOptions();
    }

    public DocxInspectionResult Inspect(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var parts = new List<DocxPartInspection>();
        var externalTargets = new List<string>();
        var errors = new List<string>();
        var features = DocxFeatureFlags.None;

        try
        {
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);

            if (archive.Entries.Count > _options.MaxEntryCount)
            {
                return Incomplete(
                    $"DOCX contains {archive.Entries.Count} ZIP entries; limit is {_options.MaxEntryCount}.");
            }

            var totalBytes = archive.Entries.Sum(entry => entry.Length);

            if (totalBytes > _options.MaxTotalUncompressedBytes)
            {
                return Incomplete(
                    $"DOCX uncompressed size is {totalBytes} bytes; limit is {_options.MaxTotalUncompressedBytes} bytes.");
            }

            foreach (var entry in archive.Entries)
            {
                var path = NormalizePath(entry.FullName);
                var kind = Classify(path);
                features |= FeaturesFromKind(kind);

                string? searchableText = null;

                if (IsXml(kind, path))
                {
                    if (entry.Length > _options.MaxXmlEntryBytes)
                    {
                        errors.Add(
                            $"XML part '{path}' is {entry.Length} bytes and exceeds the {_options.MaxXmlEntryBytes}-byte inspection limit.");
                    }
                    else
                    {
                        var parsed = ReadXmlPart(entry, path);
                        searchableText = parsed.SearchableText;
                        features |= parsed.Features;
                        externalTargets.AddRange(parsed.ExternalTargets);

                        if (parsed.Error is not null)
                        {
                            errors.Add(parsed.Error);
                        }
                    }
                }

                parts.Add(
                    new DocxPartInspection(
                        path,
                        kind,
                        entry.Length,
                        searchableText));
            }
        }
        catch (InvalidDataException ex)
        {
            errors.Add($"Input is not a valid readable DOCX/ZIP package: {ex.Message}");
        }
        catch (IOException ex)
        {
            errors.Add($"DOCX package could not be read completely: {ex.Message}");
        }

        return new DocxInspectionResult(
            errors.Count == 0,
            features,
            parts,
            externalTargets.Distinct(StringComparer.Ordinal).ToArray(),
            errors);

        DocxInspectionResult Incomplete(string error) =>
            new(
                false,
                features,
                parts,
                externalTargets,
                new[] { error });
    }

    private static ParsedXmlPart ReadXmlPart(ZipArchiveEntry entry, string path)
    {
        try
        {
            using var entryStream = entry.Open();
            using var reader = XmlReader.Create(
                entryStream,
                new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = 16 * 1024 * 1024,
                    IgnoreComments = false,
                    IgnoreProcessingInstructions = false
                });

            var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
            var features = DocxFeatureFlags.None;

            if (document.Descendants().Any(element =>
                    TrackedChangeElements.Contains(element.Name.LocalName)))
            {
                features |= DocxFeatureFlags.TrackedChanges;
            }

            if (document.Descendants().Any(element =>
                    element.Name.LocalName == "vanish"))
            {
                features |= DocxFeatureFlags.HiddenTextFormatting;
            }

            var externalTargets = document
                .Descendants()
                .Where(element => element.Name.LocalName == "Relationship")
                .Where(element =>
                    string.Equals(
                        element.Attributes().FirstOrDefault(attribute =>
                            attribute.Name.LocalName == "TargetMode")?.Value,
                        "External",
                        StringComparison.OrdinalIgnoreCase))
                .Select(element =>
                    element.Attributes().FirstOrDefault(attribute =>
                        attribute.Name.LocalName == "Target")?.Value)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Cast<string>()
                .ToArray();

            if (externalTargets.Length > 0)
            {
                features |= DocxFeatureFlags.ExternalRelationships;
            }

            var textValues = document
                .DescendantNodes()
                .OfType<XText>()
                .Select(node => node.Value)
                .Where(value => !string.IsNullOrWhiteSpace(value));

            var attributeValues = document
                .Descendants()
                .Attributes()
                .Select(attribute => attribute.Value)
                .Where(value => !string.IsNullOrWhiteSpace(value));

            var searchableText = string.Join(
                "\n",
                textValues.Concat(attributeValues));

            return new ParsedXmlPart(
                searchableText,
                features,
                externalTargets,
                null);
        }
        catch (Exception ex) when (ex is XmlException or InvalidOperationException or IOException)
        {
            return new ParsedXmlPart(
                null,
                DocxFeatureFlags.None,
                Array.Empty<string>(),
                $"XML part '{path}' could not be inspected completely: {ex.Message}");
        }
    }

    private static DocxPartKind Classify(string path)
    {
        if (path.Equals("word/document.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.MainDocument;
        }

        if (path.StartsWith("word/header", StringComparison.OrdinalIgnoreCase) &&
            path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Header;
        }

        if (path.StartsWith("word/footer", StringComparison.OrdinalIgnoreCase) &&
            path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Footer;
        }

        if (path.StartsWith("word/comments", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Comments;
        }

        if (path.Equals("word/footnotes.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Footnotes;
        }

        if (path.Equals("word/endnotes.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Endnotes;
        }

        if (path.Equals("docProps/core.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.CoreProperties;
        }

        if (path.Equals("docProps/app.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.ExtendedProperties;
        }

        if (path.Equals("docProps/custom.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.CustomProperties;
        }

        if (path.StartsWith("customXml/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.CustomXml;
        }

        if (path.EndsWith(".rels", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Relationships;
        }

        if (path.StartsWith("word/embeddings/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.EmbeddedObject;
        }

        if (path.StartsWith("word/media/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Media;
        }

        if (path.Equals("word/vbaProject.bin", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.MacroProject;
        }

        if (path.StartsWith("_xmlsignatures/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.DigitalSignature;
        }

        return path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)
            ? DocxPartKind.OtherXml
            : DocxPartKind.OtherBinary;
    }

    private static DocxFeatureFlags FeaturesFromKind(DocxPartKind kind) =>
        kind switch
        {
            DocxPartKind.CoreProperties or
            DocxPartKind.ExtendedProperties or
            DocxPartKind.CustomProperties => DocxFeatureFlags.Metadata,
            DocxPartKind.Comments => DocxFeatureFlags.Comments,
            DocxPartKind.CustomXml => DocxFeatureFlags.CustomXml,
            DocxPartKind.EmbeddedObject => DocxFeatureFlags.EmbeddedObjects,
            DocxPartKind.MacroProject => DocxFeatureFlags.Macros,
            DocxPartKind.DigitalSignature => DocxFeatureFlags.DigitalSignatures,
            _ => DocxFeatureFlags.None
        };

    private static bool IsXml(DocxPartKind kind, string path) =>
        kind is not (
            DocxPartKind.EmbeddedObject or
            DocxPartKind.Media or
            DocxPartKind.MacroProject) &&
        (path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) ||
         path.EndsWith(".rels", StringComparison.OrdinalIgnoreCase));

    private static string NormalizePath(string path) =>
        path.Replace('\\', '/').TrimStart('/');

    private sealed record ParsedXmlPart(
        string? SearchableText,
        DocxFeatureFlags Features,
        IReadOnlyList<string> ExternalTargets,
        string? Error);
}
