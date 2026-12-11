using Sasd.DocumentSanitizer.Core.Transformation;
using Sasd.DocumentSanitizer.Core.Verification;

namespace Sasd.DocumentSanitizer.Documents.Docx;

public sealed record DocxReplacementRecord(
    string PartPath,
    DocxPartKind PartKind,
    int TextNodeIndex,
    ReplacementRecord Replacement);

public sealed record DocxSanitizationResult(
    VerificationStatus Status,
    bool TransformationComplete,
    DocxAnalysisResult InputAnalysis,
    DocxAnalysisResult? OutputAnalysis,
    VerificationResult? ExactLeakVerification,
    IReadOnlyList<DocxReplacementRecord> Replacements,
    IReadOnlyList<DocxStructuralAction> StructuralActions,
    IReadOnlyList<string> Reasons);
