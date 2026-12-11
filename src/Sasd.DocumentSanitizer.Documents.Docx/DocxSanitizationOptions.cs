namespace Sasd.DocumentSanitizer.Documents.Docx;

public sealed record DocxSanitizationOptions
{
    public bool RemoveComments { get; init; } = true;

    public bool AcceptSimpleTrackedChanges { get; init; } = true;
}
