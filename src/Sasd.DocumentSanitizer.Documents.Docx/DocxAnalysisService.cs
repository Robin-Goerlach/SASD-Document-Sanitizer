using Sasd.DocumentSanitizer.Core.Detection;

namespace Sasd.DocumentSanitizer.Documents.Docx;

public sealed record DocxPartFinding(
    string PartPath,
    DocxPartKind PartKind,
    DetectionFinding Finding);

public sealed record DocxAnalysisResult(
    DocxInspectionResult Inspection,
    IReadOnlyList<DocxPartFinding> Findings);

public sealed class DocxAnalysisService
{
    private readonly DocxInspector _inspector;
    private readonly DetectionPipeline _pipeline;

    public DocxAnalysisService(
        DetectionPipeline pipeline,
        DocxInspector? inspector = null)
    {
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
        _inspector = inspector ?? new DocxInspector();
    }

    public DocxAnalysisResult Analyze(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var inspection = _inspector.Inspect(stream);

        if (!inspection.IsComplete)
        {
            return new DocxAnalysisResult(
                inspection,
                Array.Empty<DocxPartFinding>());
        }

        var findings = inspection.Parts
            .Where(part => !string.IsNullOrWhiteSpace(part.SearchableText))
            .SelectMany(part =>
                _pipeline
                    .Detect(part.SearchableText!)
                    .Select(finding =>
                        new DocxPartFinding(
                            part.Path,
                            part.Kind,
                            finding)))
            .ToArray();

        return new DocxAnalysisResult(inspection, findings);
    }
}
