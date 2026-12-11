using System.IO.Compression;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Documents.Docx;
using Xunit;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class DocxAnalysisServiceTests
{
    [Fact]
    public void Analyze_ReportsWhichPackagePartContainsSensitiveData()
    {
        using var package = CreatePackage(
            ("word/document.xml",
                """
                <w:document xmlns:w="urn:test-word">
                  <w:body><w:p><w:r><w:t>Contact peter@example.org</w:t></w:r></w:p></w:body>
                </w:document>
                """),
            ("docProps/core.xml",
                """
                <cp:coreProperties xmlns:cp="urn:test-core" xmlns:dc="urn:test-dc">
                  <dc:creator>admin@example.org</dc:creator>
                </cp:coreProperties>
                """));

        var service = new DocxAnalysisService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Analyze(package);

        Assert.True(result.Inspection.IsComplete);
        Assert.Contains(
            result.Findings,
            finding =>
                finding.PartKind == DocxPartKind.MainDocument &&
                finding.Finding.Category == SensitiveDataCategory.Email);
        Assert.Contains(
            result.Findings,
            finding =>
                finding.PartKind == DocxPartKind.CoreProperties &&
                finding.Finding.Category == SensitiveDataCategory.Email);
    }

    [Fact]
    public void Analyze_ReconstructsSensitiveValueAcrossWordRuns()
    {
        using var package = CreatePackage(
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

        var service = new DocxAnalysisService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Analyze(package);

        var email = Assert.Single(
            result.Findings,
            finding => finding.Finding.Category == SensitiveDataCategory.Email);

        Assert.Equal("peter@example.org", email.Finding.CanonicalValue);
        Assert.Equal(DocxPartKind.MainDocument, email.PartKind);
    }

    [Fact]
    public void Analyze_DoesNotTreatOoxmlRelationshipTypeUriAsSensitiveUrl()
    {
        using var package = CreatePackage(
            ("word/_rels/document.xml.rels",
                """
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship
                    Id="rId1"
                    Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"
                    Target="styles.xml" />
                </Relationships>
                """));

        var service = new DocxAnalysisService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Analyze(package);

        Assert.True(result.Inspection.IsComplete);
        Assert.DoesNotContain(
            result.Findings,
            finding => finding.Finding.Category == SensitiveDataCategory.Url);
    }

    [Fact]
    public void Analyze_DoesNotPretendToAnalyzeIncompletePackage()
    {
        using var package = CreatePackage(
            ("word/document.xml", "<broken>"));

        var service = new DocxAnalysisService(
            DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Analyze(package);

        Assert.False(result.Inspection.IsComplete);
        Assert.Empty(result.Findings);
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
