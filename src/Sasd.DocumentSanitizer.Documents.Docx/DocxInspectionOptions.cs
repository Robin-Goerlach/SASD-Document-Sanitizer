namespace Sasd.DocumentSanitizer.Documents.Docx;

public sealed record DocxInspectionOptions
{
    public int MaxEntryCount { get; init; } = 5_000;

    public long MaxXmlEntryBytes { get; init; } = 8 * 1024 * 1024;

    public long MaxTotalUncompressedBytes { get; init; } = 256 * 1024 * 1024;
}
