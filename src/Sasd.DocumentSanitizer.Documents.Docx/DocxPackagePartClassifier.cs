namespace Sasd.DocumentSanitizer.Documents.Docx;

internal static class DocxPackagePartClassifier
{
    public static string NormalizePath(string path) =>
        path.Replace('\\', '/').TrimStart('/');

    public static DocxPartKind Classify(string path)
    {
        if (path.Equals("word/document.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.MainDocument;
        }

        if (path.StartsWith("word/header", StringComparison.OrdinalIgnoreCase) &&
            path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Header;
        }

        if (path.StartsWith("word/footer", StringComparison.OrdinalIgnoreCase) &&
            path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Footer;
        }

        if (path.StartsWith("word/comments", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Comments;
        }

        if (path.Equals("word/footnotes.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Footnotes;
        }

        if (path.Equals("word/endnotes.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Endnotes;
        }

        if (path.Equals("docProps/core.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.CoreProperties;
        }

        if (path.Equals("docProps/app.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.ExtendedProperties;
        }

        if (path.Equals("docProps/custom.xml", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.CustomProperties;
        }

        if (path.StartsWith("customXml/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.CustomXml;
        }

        if (path.EndsWith(".rels", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Relationships;
        }

        if (path.StartsWith("word/embeddings/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.EmbeddedObject;
        }

        if (path.StartsWith("word/media/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.Media;
        }

        if (path.Equals("word/vbaProject.bin", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.MacroProject;
        }

        if (path.StartsWith("_xmlsignatures/", StringComparison.OrdinalIgnoreCase))
        {
            return DocxPartKind.DigitalSignature;
        }

        return path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)
            ? DocxPartKind.OtherXml
            : DocxPartKind.OtherBinary;
    }

    public static DocxFeatureFlags FeaturesFromKind(DocxPartKind kind) =>
        kind switch
        {
            DocxPartKind.CoreProperties or
            DocxPartKind.ExtendedProperties or
            DocxPartKind.CustomProperties => DocxFeatureFlags.Metadata,
            DocxPartKind.Comments => DocxFeatureFlags.Comments,
            DocxPartKind.CustomXml => DocxFeatureFlags.CustomXml,
            DocxPartKind.EmbeddedObject => DocxFeatureFlags.EmbeddedObjects,
            DocxPartKind.MacroProject => DocxFeatureFlags.Macros,
            DocxPartKind.DigitalSignature => DocxFeatureFlags.DigitalSignatures,
            _ => DocxFeatureFlags.None
        };

    public static bool IsXml(DocxPartKind kind, string path) =>
        kind is not (
            DocxPartKind.EmbeddedObject or
            DocxPartKind.Media or
            DocxPartKind.MacroProject) &&
        (path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) ||
         path.EndsWith(".rels", StringComparison.OrdinalIgnoreCase));

    public static bool IsTextTransformable(DocxPartKind kind) =>
        kind is
            DocxPartKind.MainDocument or
            DocxPartKind.Header or
            DocxPartKind.Footer or
            DocxPartKind.Comments or
            DocxPartKind.Footnotes or
            DocxPartKind.Endnotes or
            DocxPartKind.CoreProperties or
            DocxPartKind.ExtendedProperties or
            DocxPartKind.CustomProperties or
            DocxPartKind.CustomXml or
            DocxPartKind.Relationships or
            DocxPartKind.OtherXml;
}
