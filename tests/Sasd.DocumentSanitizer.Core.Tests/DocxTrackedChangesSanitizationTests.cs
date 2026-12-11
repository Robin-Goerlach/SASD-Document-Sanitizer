using System.IO.Compression;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Verification;
using Sasd.DocumentSanitizer.Documents.Docx;
using Xunit;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class DocxTrackedChangesSanitizationTests
{
    [Fact]
    public void Sanitize_AcceptsSimpleInsertionsAndDeletions()
    {
        using var input = CreatePackage(
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body>
                    <w:p>
                      <w:r><w:t>Current text. </w:t></w:r>
                      <w:del>
                        <w:r><w:delText>old@example.org</w:delText></w:r>
                      </w:del>
                      <w:ins>
                        <w:r><w:t>new@example.org</w:t></w:r>
                      </w:ins>
                    </w:p>
                  </w:body>
                </w:document>
                """));
        using var output = new MemoryStream();

        var service = new DocxSanitizationService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Sanitize(input, output);

        Assert.Equal(VerificationStatus.Pass, result.Status);
        Assert.Single(result.Replacements);
        Assert.Contains(
            result.StructuralActions,
            action => action.Kind == DocxStructuralActionKind.RemoveElement);
        Assert.Contains(
            result.StructuralActions,
            action => action.Kind == DocxStructuralActionKind.UnwrapElement);

        var xml = ReadEntry(output, "word/document.xml");

        Assert.DoesNotContain("<w:del", xml, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<w:ins", xml, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            "old@example.org",
            xml,
            StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            "new@example.org",
            xml,
            StringComparison.OrdinalIgnoreCase);
        Assert.Contains("[EMAIL_1]", xml);
    }

    [Fact]
    public void Sanitize_LeavesUnsupportedPropertyRevisionAsWarn()
    {
        using var input = CreatePackage(
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body>
                    <w:p>
                      <w:pPr>
                        <w:pPrChange w:id="1">
                          <w:pPr><w:keepNext /></w:pPr>
                        </w:pPrChange>
                      </w:pPr>
                      <w:r><w:t>No sensitive data.</w:t></w:r>
                    </w:p>
                  </w:body>
                </w:document>
                """));
        using var output = new MemoryStream();

        var service = new DocxSanitizationService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Sanitize(input, output);

        Assert.Equal(VerificationStatus.Warn, result.Status);
        Assert.True(
            result.OutputAnalysis!.Inspection.Features.HasFlag(
                DocxFeatureFlags.TrackedChanges));
        Assert.Contains(
            result.Reasons,
            reason => reason.Contains(
                "TrackedChanges",
                StringComparison.OrdinalIgnoreCase));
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
