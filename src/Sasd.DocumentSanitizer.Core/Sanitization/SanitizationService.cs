using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;
using Sasd.DocumentSanitizer.Core.Transformation;
using Sasd.DocumentSanitizer.Core.Verification;

namespace Sasd.DocumentSanitizer.Core.Sanitization;

public sealed record SanitizationProcessResult(
    IReadOnlyList<DetectionFinding> Findings,
    TextSanitizationResult Transformation,
    VerificationResult Verification);

public sealed class SanitizationService
{
    private readonly DetectionPipeline _pipeline;
    private readonly TextSanitizer _sanitizer;
    private readonly LeakVerifier _verifier;

    public SanitizationService(
        DetectionPipeline pipeline,
        TextSanitizer? sanitizer = null,
        LeakVerifier? verifier = null)
    {
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
        _sanitizer = sanitizer ?? new TextSanitizer();
        _verifier = verifier ?? new LeakVerifier();
    }

    public SanitizationProcessResult Process(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var findings = _pipeline.Detect(text);
        var pseudonyms = new PseudonymMap();
        var transformation = _sanitizer.Sanitize(text, findings, pseudonyms);
        var verification = _verifier.Verify(transformation.SanitizedText, transformation.Replacements);

        return new SanitizationProcessResult(findings, transformation, verification);
    }
}
