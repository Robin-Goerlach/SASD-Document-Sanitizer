using System.IO.Compression;
using System.Text;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Verification;
using Sasd.DocumentSanitizer.Documents.Docx;
using Xunit;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class DocxSanitizationServiceTests
{
    [Fact]
    public void Sanitize_ReplacesSingleNodeEmailAndPassesCleanDocument()
    {
        using var input = CreatePackage(
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body>
                    <w:p><w:r><w:t>Contact peter@example.org</w:t></w:r></w:p>
                  </w:body>
                </w:document>
                """));
        using var output = new MemoryStream();

        var service = new DocxSanitizationService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Sanitize(input, output);

        Assert.Equal(VerificationStatus.Pass, result.Status);
        Assert.True(result.TransformationComplete);
        Assert.Single(result.Replacements);
        Assert.NotNull(result.OutputAnalysis);
        Assert.Empty(result.OutputAnalysis!.Findings);

        var xml = ReadEntry(output, "word/document.xml");
        Assert.Contains("[EMAIL_1]", xml);
        Assert.DoesNotContain(
            "peter@example.org",
            xml,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Sanitize_SplitRunEmailFailsClosedAfterOutputReanalysis()
    {
        using var input = CreatePackage(
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body>
                    <w:p>
                      <w:r><w:t>Contact peter@</w:t></w:r>
                      <w:r><w:t>example.org</w:t></w:r>
                    </w:p>
                  </w:body>
                </w:document>
                """));
        using var output = new MemoryStream();

        var service = new DocxSanitizationService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Sanitize(input, output);

        Assert.Equal(VerificationStatus.Fail, result.Status);
        Assert.True(result.TransformationComplete);
        Assert.Empty(result.Replacements);
        Assert.NotNull(result.OutputAnalysis);
        Assert.Contains(
            result.OutputAnalysis!.Findings,
            finding => finding.Finding.Category == SensitiveDataCategory.Email);
        Assert.Contains(
            result.Reasons,
            reason => reason.Contains(
                "still contains",
                StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Sanitize_CommentsWarnWhenRemovalPolicyIsDisabled()
    {
        using var input = CreatePackage(
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body><w:p><w:r><w:t>No sensitive value.</w:t></w:r></w:p></w:body>
                </w:document>
                """),
            ("word/comments.xml",
                """
                <w:comments xmlns:w="urn:test-word">
                  <w:comment><w:p><w:r><w:t>review note</w:t></w:r></w:p></w:comment>
                </w:comments>
                """));
        using var output = new MemoryStream();

        var service = new DocxSanitizationService(
            DetectionPipeline.CreateHighConfidenceDefault(),
            options: new DocxSanitizationOptions
            {
                RemoveComments = false
            });

        var result = service.Sanitize(input, output);

        Assert.Equal(VerificationStatus.Warn, result.Status);
        Assert.True(result.OutputAnalysis!.Inspection.Features.HasFlag(
            DocxFeatureFlags.Comments));
    }

    [Fact]
    public void Sanitize_InvalidInputFailsBeforeTransformation()
    {
        using var input = new MemoryStream(
            Encoding.UTF8.GetBytes("not a zip package"));
        using var output = new MemoryStream();

        var service = new DocxSanitizationService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Sanitize(input, output);

        Assert.Equal(VerificationStatus.Fail, result.Status);
        Assert.False(result.TransformationComplete);
        Assert.Null(result.OutputAnalysis);
        Assert.Equal(0, output.Length);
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
