namespace Sasd.DocumentSanitizer.Documents.Docx;

public enum DocxStructuralActionKind
{
    RemovePart,
    RemoveElement,
    RemoveRelationship,
    RemoveContentTypeOverride
}

public sealed record DocxStructuralAction(
    DocxStructuralActionKind Kind,
    string PartPath,
    int Count,
    string Description);
