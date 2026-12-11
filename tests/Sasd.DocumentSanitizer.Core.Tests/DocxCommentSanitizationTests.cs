using System.IO.Compression;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Verification;
using Sasd.DocumentSanitizer.Documents.Docx;
using Xunit;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class DocxCommentSanitizationTests
{
    [Fact]
    public void Sanitize_RemovesCommentPackageGraphAndPasses()
    {
        using var input = CreatePackage(
            ("[Content_Types].xml",
                """
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Override PartName="/word/document.xml" ContentType="application/main+xml" />
                  <Override PartName="/word/comments.xml" ContentType="application/comments+xml" />
                  <Override PartName="/word/people.xml" ContentType="application/people+xml" />
                </Types>
                """),
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body>
                    <w:p>
                      <w:commentRangeStart w:id="0" />
                      <w:r><w:t>Reviewed text</w:t></w:r>
                      <w:commentRangeEnd w:id="0" />
                      <w:r><w:commentReference w:id="0" /></w:r>
                    </w:p>
                  </w:body>
                </w:document>
                """),
            ("word/_rels/document.xml.rels",
                """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship
                    Id="rIdComments"
                    Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments"
                    Target="comments.xml" />
                  <Relationship
                    Id="rIdStyles"
                    Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"
                    Target="styles.xml" />
                </Relationships>
                """),
            ("word/comments.xml",
                """
                <w:comments xmlns:w="urn:test-word">
                  <w:comment w:id="0" w:author="Reviewer">
                    <w:p><w:r><w:t>Internal review note</w:t></w:r></w:p>
                  </w:comment>
                </w:comments>
                """),
            ("word/people.xml",
                """
                <w15:people xmlns:w15="urn:test-people">
                  <w15:person w15:author="Reviewer" />
                </w15:people>
                """));
        using var output = new MemoryStream();

        var service = new DocxSanitizationService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Sanitize(input, output);

        Assert.Equal(VerificationStatus.Pass, result.Status);
        Assert.NotEmpty(result.StructuralActions);
        Assert.False(
            result.OutputAnalysis!.Inspection.Features.HasFlag(
                DocxFeatureFlags.Comments));

        var entries = ListEntries(output);

        Assert.DoesNotContain(
            entries,
            path => path.StartsWith(
                "word/comments",
                StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(
            entries,
            path => path.Equals(
                "word/people.xml",
                StringComparison.OrdinalIgnoreCase));

        var documentXml = ReadEntry(output, "word/document.xml");
        Assert.DoesNotContain("commentRangeStart", documentXml);
        Assert.DoesNotContain("commentRangeEnd", documentXml);
        Assert.DoesNotContain("commentReference", documentXml);

        var relationships = ReadEntry(
            output,
            "word/_rels/document.xml.rels");
        Assert.DoesNotContain(
            "/comments",
            relationships,
            StringComparison.OrdinalIgnoreCase);
        Assert.Contains(
            "/styles",
            relationships,
            StringComparison.OrdinalIgnoreCase);

        var contentTypes = ReadEntry(output, "[Content_Types].xml");
        Assert.DoesNotContain(
            "/word/comments",
            contentTypes,
            StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            "/word/people.xml",
            contentTypes,
            StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/word/document.xml", contentTypes);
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

    private static IReadOnlyList<string> ListEntries(Stream package)
    {
        package.Position = 0;

        using var archive =
            new ZipArchive(package, ZipArchiveMode.Read, leaveOpen: true);

        return archive.Entries
            .Select(entry => entry.FullName)
            .ToArray();
    }

    private static string ReadEntry(Stream package, string path)
    {
        package.Position = 0;

        using var archive =
            new ZipArchive(package, ZipArchiveMode.Read, leaveOpen: true);
        var entry = archive.GetEntry(path)
            ?? throw new InvalidOperationException($"Missing entry '{path}'.");

        using var reader = new StreamReader(entry.Open());
        return reader.ReadToEnd();
    }
}
