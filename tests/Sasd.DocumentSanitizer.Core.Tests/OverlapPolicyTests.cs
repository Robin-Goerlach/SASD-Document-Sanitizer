using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;
using Sasd.DocumentSanitizer.Core.Review;
using Sasd.DocumentSanitizer.Core.Transformation;
using Xunit;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class OverlapPolicyTests
{
    [Fact]
    public void DetectionPipeline_PreservesOverlappingCandidatesForReview()
    {
        const string text = "See https://192.168.20.254/private";

        var findings = DetectionPipeline.CreateHighConfidenceDefault().Detect(text);
        var session = ReviewSession.Create(findings);

        Assert.Contains(
            findings,
            finding => finding.Category == SensitiveDataCategory.Url);
        Assert.Contains(
            findings,
            finding => finding.Category == SensitiveDataCategory.IpAddress);
        Assert.Single(session.Conflicts);
        Assert.Equal(ReviewConflictType.Overlap, session.Conflicts[0].Type);
    }

    [Fact]
    public void AutomaticPolicy_PrefersContainingUrlOverEmbeddedIp()
    {
        const string text = "See https://192.168.20.254/private";

        var findings = DetectionPipeline.CreateHighConfidenceDefault().Detect(text);
        var reviewed = new HighConfidenceAutomaticPolicy()
            .Apply(ReviewSession.Create(findings));

        var url = Assert.Single(
            reviewed.Items,
            item => item.Finding.Category == SensitiveDataCategory.Url);
        var ip = Assert.Single(
            reviewed.Items,
            item => item.Finding.Category == SensitiveDataCategory.IpAddress);

        Assert.Equal(ReviewState.Accepted, url.State);
        Assert.Equal(ReviewState.Rejected, ip.State);

        var transformed = new TextSanitizer()
            .Sanitize(text, reviewed, new PseudonymMap());

        Assert.Equal("See [URL_1]", transformed.SanitizedText);
    }
}
