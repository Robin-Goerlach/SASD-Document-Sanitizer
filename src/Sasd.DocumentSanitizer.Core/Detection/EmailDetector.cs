using System.Text.RegularExpressions;

namespace Sasd.DocumentSanitizer.Core.Detection;

public sealed class EmailDetector : RegexDetector
{
    private const string Pattern =
        @"(?<![A-Z0-9._%+\-])(?<email>[A-Z0-9._%+\-]+@[A-Z0-9.\-]+\.[A-Z]{2,63})(?![A-Z0-9._%+\-])";

    public EmailDetector()
        : base("detector.email.v1", Pattern, RegexOptions.IgnoreCase)
    {
    }

    protected override DetectionFinding CreateFinding(Match match)
    {
        var group = match.Groups["email"];

        return new DetectionFinding(
            SensitiveDataCategory.Email,
            group.Value,
            group.Value.ToLowerInvariant(),
            group.Index,
            group.Length,
            0.99,
            Id,
            "E-mail syntax matched a conservative address pattern.");
    }
}
