using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;
using Sasd.DocumentSanitizer.Core.Review;
using Sasd.DocumentSanitizer.Core.Transformation;
using Sasd.DocumentSanitizer.Core.Verification;

namespace Sasd.DocumentSanitizer.Documents.Docx;

public sealed class DocxSanitizationService
{
    private const DocxFeatureFlags ResidualRiskFeatures =
        DocxFeatureFlags.Comments |
        DocxFeatureFlags.TrackedChanges |
        DocxFeatureFlags.HiddenTextFormatting |
        DocxFeatureFlags.CustomXml |
        DocxFeatureFlags.ExternalRelationships |
        DocxFeatureFlags.EmbeddedObjects |
        DocxFeatureFlags.Macros |
        DocxFeatureFlags.DigitalSignatures;

    private readonly DetectionPipeline _pipeline;
    private readonly IReviewPolicy _reviewPolicy;
    private readonly DocxAnalysisService _analysis;
    private readonly TextSanitizer _textSanitizer;
    private readonly LeakVerifier _leakVerifier;

    public DocxSanitizationService(
        DetectionPipeline pipeline,
        IReviewPolicy? reviewPolicy = null,
        DocxInspector? inspector = null,
        TextSanitizer? textSanitizer = null,
        LeakVerifier? leakVerifier = null)
    {
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
        _reviewPolicy = reviewPolicy ?? new HighConfidenceAutomaticPolicy();
        _analysis = new DocxAnalysisService(_pipeline, inspector);
        _textSanitizer = textSanitizer ?? new TextSanitizer();
        _leakVerifier = leakVerifier ?? new LeakVerifier();
    }

    public DocxSanitizationResult Sanitize(Stream input, Stream output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        if (!input.CanRead || !input.CanSeek)
        {
            throw new ArgumentException(
                "Input stream must be readable and seekable.",
                nameof(input));
        }

        if (!output.CanRead || !output.CanWrite || !output.CanSeek)
        {
            throw new ArgumentException(
                "Output stream must be readable, writable and seekable for post-export verification.",
                nameof(output));
        }

        ResetIfSeekable(input);
        var inputAnalysis = _analysis.Analyze(input);

        if (!inputAnalysis.Inspection.IsComplete)
        {
            return new DocxSanitizationResult(
                VerificationStatus.Fail,
                false,
                inputAnalysis,
                null,
                null,
                Array.Empty<DocxReplacementRecord>(),
                new[] { "Input DOCX could not be inspected completely." });
        }

        ResetIfSeekable(input);
        output.SetLength(0);
        output.Position = 0;

        var pseudonyms = new PseudonymMap();
        var replacements = new List<DocxReplacementRecord>();
        var transformationErrors = new List<string>();

        try
        {
            TransformPackage(
                input,
                output,
                pseudonyms,
                replacements,
                transformationErrors);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or XmlException)
        {
            transformationErrors.Add(
                $"DOCX transformation failed before verification: {ex.Message}");
        }

        if (transformationErrors.Count > 0)
        {
            return new DocxSanitizationResult(
                VerificationStatus.Fail,
                false,
                inputAnalysis,
                null,
                null,
                replacements,
                transformationErrors);
        }

        output.Flush();
        output.Position = 0;
        var outputAnalysis = _analysis.Analyze(output);

        var reasons = new List<string>();

        if (!outputAnalysis.Inspection.IsComplete)
        {
            reasons.Add("Produced DOCX could not be re-opened and inspected completely.");
        }

        if (outputAnalysis.Findings.Count > 0)
        {
            reasons.Add(
                $"Produced DOCX still contains {outputAnalysis.Findings.Count} high-confidence sensitive finding(s).");
        }

        var outputSearchableText = string.Join(
            "\n",
            outputAnalysis.Inspection.Parts
                .Select(part => part.SearchableText)
                .Where(text => !string.IsNullOrWhiteSpace(text)));

        var exactLeakVerification = _leakVerifier.Verify(
            outputSearchableText,
            replacements.Select(item => item.Replacement).ToArray());

        if (exactLeakVerification.Status == VerificationStatus.Fail)
        {
            reasons.Add(
                $"Produced DOCX still contains {exactLeakVerification.Leaks.Count} replaced original value(s).");
        }

        if (!outputAnalysis.Inspection.IsComplete ||
            outputAnalysis.Findings.Count > 0 ||
            exactLeakVerification.Status == VerificationStatus.Fail)
        {
            return new DocxSanitizationResult(
                VerificationStatus.Fail,
                true,
                inputAnalysis,
                outputAnalysis,
                exactLeakVerification,
                replacements,
                reasons);
        }

        var residualRisks =
            outputAnalysis.Inspection.Features & ResidualRiskFeatures;

        if (residualRisks != DocxFeatureFlags.None)
        {
            reasons.Add(
                $"Produced DOCX still contains review-required feature(s): {residualRisks}.");

            return new DocxSanitizationResult(
                VerificationStatus.Warn,
                true,
                inputAnalysis,
                outputAnalysis,
                exactLeakVerification,
                replacements,
                reasons);
        }

        return new DocxSanitizationResult(
            VerificationStatus.Pass,
            true,
            inputAnalysis,
            outputAnalysis,
            exactLeakVerification,
            replacements,
            Array.Empty<string>());
    }

    private void TransformPackage(
        Stream input,
        Stream output,
        PseudonymMap pseudonyms,
        ICollection<DocxReplacementRecord> replacements,
        ICollection<string> errors)
    {
        using var sourceArchive =
            new ZipArchive(input, ZipArchiveMode.Read, leaveOpen: true);
        using var targetArchive =
            new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true);

        foreach (var sourceEntry in sourceArchive.Entries)
        {
            var partPath =
                DocxPackagePartClassifier.NormalizePath(sourceEntry.FullName);
            var kind = DocxPackagePartClassifier.Classify(partPath);

            var targetEntry = targetArchive.CreateEntry(
                sourceEntry.FullName,
                CompressionLevel.Optimal);

            targetEntry.LastWriteTime = sourceEntry.LastWriteTime;
            targetEntry.ExternalAttributes = sourceEntry.ExternalAttributes;

            if (!DocxPackagePartClassifier.IsXml(kind, partPath) ||
                !DocxPackagePartClassifier.IsTextTransformable(kind))
            {
                CopyEntry(sourceEntry, targetEntry);
                continue;
            }

            var transformed = TransformXmlEntry(
                sourceEntry,
                targetEntry,
                partPath,
                kind,
                pseudonyms,
                replacements);

            if (!transformed)
            {
                errors.Add(
                    $"XML part '{partPath}' could not be transformed safely.");
            }
        }
    }

    private bool TransformXmlEntry(
        ZipArchiveEntry sourceEntry,
        ZipArchiveEntry targetEntry,
        string partPath,
        DocxPartKind kind,
        PseudonymMap pseudonyms,
        ICollection<DocxReplacementRecord> replacements)
    {
        XDocument document;

        try
        {
            using var source = sourceEntry.Open();
            using var reader = XmlReader.Create(
                source,
                new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = 16 * 1024 * 1024
                });

            document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        }
        catch (Exception ex) when (ex is XmlException or IOException)
        {
            return false;
        }

        var nodes = document
            .DescendantNodes()
            .OfType<XText>()
            .ToArray();

        for (var index = 0; index < nodes.Length; index++)
        {
            var node = nodes[index];

            if (string.IsNullOrWhiteSpace(node.Value))
            {
                continue;
            }

            var findings = _pipeline.Detect(node.Value);

            if (findings.Count == 0)
            {
                continue;
            }

            var review =
                _reviewPolicy.Apply(ReviewSession.Create(findings));
            var transformed =
                _textSanitizer.Sanitize(node.Value, review, pseudonyms);

            if (transformed.Replacements.Count == 0)
            {
                continue;
            }

            node.Value = transformed.SanitizedText;

            foreach (var replacement in transformed.Replacements)
            {
                replacements.Add(
                    new DocxReplacementRecord(
                        partPath,
                        kind,
                        index,
                        replacement));
            }
        }

        using var target = targetEntry.Open();
        using var writer = XmlWriter.Create(
            target,
            new XmlWriterSettings
            {
                Encoding = System.Text.Encoding.UTF8,
                Indent = false,
                OmitXmlDeclaration = document.Declaration is null,
                CloseOutput = false
            });

        document.Save(writer, SaveOptions.DisableFormatting);
        return true;
    }

    private static void CopyEntry(
        ZipArchiveEntry sourceEntry,
        ZipArchiveEntry targetEntry)
    {
        using var source = sourceEntry.Open();
        using var target = targetEntry.Open();
        source.CopyTo(target);
    }

    private static void ResetIfSeekable(Stream stream)
    {
        if (stream.CanSeek)
        {
            stream.Position = 0;
        }
    }
}
