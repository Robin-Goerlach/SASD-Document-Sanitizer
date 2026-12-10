using System.IO.Compression;
using Sasd.DocumentSanitizer.Documents.Docx;
using Xunit;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class DocxInspectorTests
{
    [Fact]
    public void Inspect_IdentifiesSensitiveAndActiveDocumentFeatures()
    {
        using var package = CreatePackage(
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body>
                    <w:p>
                      <w:ins><w:r><w:t>Peter Müller</w:t></w:r></w:ins>
                      <w:r><w:rPr><w:vanish /></w:rPr><w:t>hidden@example.org</w:t></w:r>
                    </w:p>
                  </w:body>
                </w:document>
                """),
            ("word/comments.xml",
                """
                <w:comments xmlns:w="urn:test-word">
                  <w:comment w:author="Lisa Müller"><w:p><w:r><w:t>secret comment</w:t></w:r></w:p></w:comment>
                </w:comments>
                """),
            ("docProps/core.xml",
                """
                <cp:coreProperties xmlns:cp="urn:test-core" xmlns:dc="urn:test-dc">
                  <dc:creator>Peter Müller</dc:creator>
                </cp:coreProperties>
                """),
            ("customXml/item1.xml",
                """
                <root><customer>ACME-4711</customer></root>
                """),
            ("word/_rels/document.xml.rels",
                """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="urn:test" Target="https://internal.example.org/person/4711" TargetMode="External" />
                </Relationships>
                """),
            ("word/embeddings/oleObject1.bin", "embedded-secret"),
            ("word/vbaProject.bin", "macro-bytes"));

        var result = new DocxInspector().Inspect(package);

        Assert.True(result.IsComplete);
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.Metadata));
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.Comments));
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.TrackedChanges));
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.HiddenTextFormatting));
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.CustomXml));
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.ExternalRelationships));
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.EmbeddedObjects));
        Assert.True(result.Features.HasFlag(DocxFeatureFlags.Macros));

        Assert.Contains(
            "https://internal.example.org/person/4711",
            result.ExternalTargets);

        var core = Assert.Single(
            result.Parts,
            part => part.Kind == DocxPartKind.CoreProperties);

        Assert.Contains("Peter Müller", core.SearchableText);
    }

    [Fact]
    public void Inspect_MalformedXmlFailsClosed()
    {
        using var package = CreatePackage(
            ("word/document.xml", """<w:document xmlns:w="urn:test"><w:body>"""));

        var result = new DocxInspector().Inspect(package);

        Assert.False(result.IsComplete);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void Inspect_EntryCountLimitFailsClosed()
    {
        using var package = CreatePackage(
            ("word/document.xml", "<root />"),
            ("word/header1.xml", "<root />"));

        var result = new DocxInspector(
            new DocxInspectionOptions { MaxEntryCount = 1 })
            .Inspect(package);

        Assert.False(result.IsComplete);
        Assert.Contains(
            result.Errors,
            error => error.Contains("limit", StringComparison.OrdinalIgnoreCase));
    }

    private static MemoryStream CreatePackage(
        params (string Path, string Content)[] entries)
    {
        var stream = new MemoryStream();

        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (path, content) in entries)
            {
                var entry = archive.CreateEntry(path);

                using var writer = new StreamWriter(entry.Open());
                writer.Write(content);
            }
        }

        stream.Position = 0;
        return stream;
    }
}
