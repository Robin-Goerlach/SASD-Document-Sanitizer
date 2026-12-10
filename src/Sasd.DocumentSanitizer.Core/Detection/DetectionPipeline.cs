namespace Sasd.DocumentSanitizer.Core.Detection;

public sealed class DetectionPipeline
{
    private readonly IReadOnlyList<IDetector> _detectors;

    public DetectionPipeline(IEnumerable<IDetector> detectors)
    {
        ArgumentNullException.ThrowIfNull(detectors);
        _detectors = detectors.ToArray();
    }

    public IReadOnlyList<DetectionFinding> Detect(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // Detection reports candidates; it does not make policy decisions.
        // Overlapping candidates are intentionally preserved so the review
        // layer can explain and resolve conflicts instead of hiding them.
        return _detectors
            .SelectMany(detector => detector.Detect(text))
            .OrderBy(finding => finding.Start)
            .ThenByDescending(finding => finding.Length)
            .ThenByDescending(finding => finding.Confidence)
            .ToArray();
    }

    public static DetectionPipeline CreateHighConfidenceDefault() =>
        new(
            new IDetector[]
            {
                new EmailDetector(),
                new IbanDetector(),
                new IpAddressDetector(),
                new UrlDetector()
            });
}
