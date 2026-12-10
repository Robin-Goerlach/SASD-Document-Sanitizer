using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;
using Sasd.DocumentSanitizer.Core.Review;
using Sasd.DocumentSanitizer.Core.Transformation;
using Sasd.DocumentSanitizer.Core.Verification;

namespace Sasd.DocumentSanitizer.Core.Sanitization;

public sealed record SanitizationProcessResult(
    IReadOnlyList<DetectionFinding> Findings,
    ReviewSession Review,
    TextSanitizationResult Transformation,
    VerificationResult Verification);

public sealed class SanitizationService
{
    private readonly DetectionPipeline _pipeline;
    private readonly IReviewPolicy _reviewPolicy;
    private readonly TextSanitizer _sanitizer;
    private readonly LeakVerifier _verifier;

    public SanitizationService(
        DetectionPipeline pipeline,
        IReviewPolicy? reviewPolicy = null,
        TextSanitizer? sanitizer = null,
        LeakVerifier? verifier = null)
    {
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
        _reviewPolicy = reviewPolicy ?? new HighConfidenceAutomaticPolicy();
        _sanitizer = sanitizer ?? new TextSanitizer();
        _verifier = verifier ?? new LeakVerifier();
    }

    public SanitizationProcessResult Process(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var findings = _pipeline.Detect(text);
        var review = _reviewPolicy.Apply(ReviewSession.Create(findings));
        var pseudonyms = new PseudonymMap();
        var transformation = _sanitizer.Sanitize(text, review, pseudonyms);
        var verification = _verifier.Verify(transformation.SanitizedText, transformation.Replacements);

        return new SanitizationProcessResult(findings, review, transformation, verification);
    }
}
