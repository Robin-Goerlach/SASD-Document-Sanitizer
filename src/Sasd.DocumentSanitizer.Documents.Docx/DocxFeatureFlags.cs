namespace Sasd.DocumentSanitizer.Documents.Docx;

[Flags]
public enum DocxFeatureFlags
{
    None = 0,
    Metadata = 1 << 0,
    Comments = 1 << 1,
    TrackedChanges = 1 << 2,
    HiddenTextFormatting = 1 << 3,
    CustomXml = 1 << 4,
    ExternalRelationships = 1 << 5,
    EmbeddedObjects = 1 << 6,
    Macros = 1 << 7,
    DigitalSignatures = 1 << 8
}
