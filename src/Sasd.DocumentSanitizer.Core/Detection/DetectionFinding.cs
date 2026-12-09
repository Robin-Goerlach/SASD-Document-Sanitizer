namespace Sasd.DocumentSanitizer.Core.Detection;

public sealed record DetectionFinding(
    SensitiveDataCategory Category,
    string Value,
    string CanonicalValue,
    int Start,
    int Length,
    double Confidence,
    string DetectorId,
    string Reason)
{
    public int End => checked(Start + Length);
}
