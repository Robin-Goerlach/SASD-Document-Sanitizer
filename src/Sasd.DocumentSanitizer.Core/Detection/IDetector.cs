namespace Sasd.DocumentSanitizer.Core.Detection;

public interface IDetector
{
    string Id { get; }

    IReadOnlyList<DetectionFinding> Detect(string text);
}
