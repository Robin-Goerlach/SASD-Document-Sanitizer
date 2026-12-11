namespace Sasd.DocumentSanitizer.Documents.Docx;

public enum DocxStructuralActionKind
{
    RemovePart,
    RemoveElement,
    UnwrapElement,
    RemoveRelationship,
    RemoveContentTypeOverride
}

public sealed record DocxStructuralAction(
    DocxStructuralActionKind Kind,
    string PartPath,
    int Count,
    string Description);
