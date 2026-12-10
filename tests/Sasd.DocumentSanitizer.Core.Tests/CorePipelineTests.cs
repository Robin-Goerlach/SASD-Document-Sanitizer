using Xunit;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;
using Sasd.DocumentSanitizer.Core.Sanitization;
using Sasd.DocumentSanitizer.Core.Transformation;
using Sasd.DocumentSanitizer.Core.Verification;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class CorePipelineTests
{
    [Fact]
    public void IbanDetector_AcceptsValidGermanIban()
    {
        var detector = new IbanDetector();

        var findings = detector.Detect("IBAN: DE89 3704 0044 0532 0130 00");

        var finding = Assert.Single(findings);
        Assert.Equal(SensitiveDataCategory.Iban, finding.Category);
        Assert.Equal("DE89370400440532013000", finding.CanonicalValue);
        Assert.Equal(1.0, finding.Confidence);
    }

    [Fact]
    public void IbanDetector_RejectsInvalidChecksum()
    {
        var detector = new IbanDetector();

        var findings = detector.Detect("IBAN: DE00 3704 0044 0532 0130 00");

        Assert.Empty(findings);
    }

    [Fact]
    public void PseudonymMap_ReusesTokenForSameCanonicalEntity()
    {
        var map = new PseudonymMap();

        var first = Finding(SensitiveDataCategory.Email, "Robin@Example.org", "robin@example.org");
        var second = Finding(SensitiveDataCategory.Email, "robin@example.org", "robin@example.org");

        Assert.Equal(map.GetOrCreate(first), map.GetOrCreate(second));
    }

    [Fact]
    public void SanitizationService_PseudonymizesAndVerifiesHighConfidenceValues()
    {
        const string input =
            "Contact robin@example.org and pay DE89 3704 0044 0532 0130 00. " +
            "Host 192.168.20.254; details https://example.org/private.";

        var service = new SanitizationService(DetectionPipeline.CreateHighConfidenceDefault());

        var result = service.Process(input);

        Assert.Equal(VerificationStatus.Pass, result.Verification.Status);
        Assert.All(result.Review.Items, item => Assert.True(item.IsTransformable));
        Assert.DoesNotContain("robin@example.org", result.Transformation.SanitizedText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DE89 3704 0044 0532 0130 00", result.Transformation.SanitizedText, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("[EMAIL_1]", result.Transformation.SanitizedText);
        Assert.Contains("[IBAN_1]", result.Transformation.SanitizedText);
        Assert.Contains("[IP_ADDRESS_1]", result.Transformation.SanitizedText);
        Assert.Contains("[URL_1]", result.Transformation.SanitizedText);
    }

    [Fact]
    public void LeakVerifier_FailsWhenOriginalValueRemains()
    {
        var verifier = new LeakVerifier();
        var replacement = new ReplacementRecord(
            SensitiveDataCategory.Email,
            "[EMAIL_1]",
            "robin@example.org",
            "robin@example.org",
            0,
            17,
            "test");

        var result = verifier.Verify(
            "The token is [EMAIL_1], but robin@example.org leaked in metadata-like text.",
            new[] { replacement });

        Assert.Equal(VerificationStatus.Fail, result.Status);
        Assert.Single(result.Leaks);
    }

    private static DetectionFinding Finding(
        SensitiveDataCategory category,
        string value,
        string canonical) =>
        new(
            category,
            value,
            canonical,
            0,
            value.Length,
            0.99,
            "test",
            "test");
}
