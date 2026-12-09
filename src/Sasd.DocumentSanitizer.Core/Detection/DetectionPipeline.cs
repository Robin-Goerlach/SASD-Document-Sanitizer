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

        var candidates = _detectors
            .SelectMany(detector => detector.Detect(text))
            .OrderByDescending(finding => finding.Confidence)
            .ThenByDescending(finding => finding.Length)
            .ThenBy(finding => finding.Start)
            .ToArray();

        // Transformation cannot safely apply overlapping edits. For the bootstrap
        // pipeline we retain the highest-confidence/longest finding and discard
        // overlaps. The later review model will expose these conflicts to users.
        var accepted = new List<DetectionFinding>();

        foreach (var candidate in candidates)
        {
            var overlaps = accepted.Any(existing =>
                candidate.Start < existing.End && existing.Start < candidate.End);

            if (!overlaps)
            {
                accepted.Add(candidate);
            }
        }

        return accepted.OrderBy(finding => finding.Start).ToArray();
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
