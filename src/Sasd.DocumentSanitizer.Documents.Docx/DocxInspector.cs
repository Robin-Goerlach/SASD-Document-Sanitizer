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
            "moveTo",
            "moveFromRangeStart",
            "moveFromRangeEnd",
            "moveToRangeStart",
            "moveToRangeEnd",
            "customXmlInsRangeStart",
            "customXmlInsRangeEnd",
            "customXmlDelRangeStart",
            "customXmlDelRangeEnd",
            "customXmlMoveFromRangeStart",
            "customXmlMoveFromRangeEnd",
            "customXmlMoveToRangeStart",
            "customXmlMoveToRangeEnd",
            "rPrChange",
            "pPrChange",
            "sectPrChange",
            "tblPrChange",
            "tblPrExChange",
            "trPrChange",
            "tcPrChange",
            "tblGridChange",
            "numberingChange",
            "cellIns",
            "cellDel",
            "cellMerge"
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
                var partPath = DocxPackagePartClassifier.NormalizePath(entry.FullName);
                var kind = DocxPackagePartClassifier.Classify(partPath);
                features |= DocxPackagePartClassifier.FeaturesFromKind(kind);

                string? searchableText = null;

                if (DocxPackagePartClassifier.IsXml(kind, partPath))
                {
                    if (entry.Length > _options.MaxXmlEntryBytes)
                    {
                        errors.Add(
                            $"XML part '{partPath}' is {entry.Length} bytes and exceeds the {_options.MaxXmlEntryBytes}-byte inspection limit.");
                    }
                    else
                    {
                        var parsed = ReadXmlPart(entry, partPath);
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
                        partPath,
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

            return new ParsedXmlPart(
                DocxXmlText.BuildSearchableText(document),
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

    private sealed record ParsedXmlPart(
        string? SearchableText,
        DocxFeatureFlags Features,
        IReadOnlyList<string> ExternalTargets,
        string? Error);
}
