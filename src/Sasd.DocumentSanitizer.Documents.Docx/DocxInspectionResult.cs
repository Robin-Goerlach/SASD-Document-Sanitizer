namespace Sasd.DocumentSanitizer.Documents.Docx;

public sealed record DocxPartInspection(
    string Path,
    DocxPartKind Kind,
    long UncompressedBytes,
    string? SearchableText);

public sealed record DocxInspectionResult(
    bool IsComplete,
    DocxFeatureFlags Features,
    IReadOnlyList<DocxPartInspection> Parts,
    IReadOnlyList<string> ExternalTargets,
    IReadOnlyList<string> Errors);
