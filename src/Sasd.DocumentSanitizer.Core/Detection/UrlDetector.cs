using System.Text.RegularExpressions;

namespace Sasd.DocumentSanitizer.Core.Detection;

public sealed class UrlDetector : RegexDetector
{
    private const string Pattern = @"\b(?<url>https?://[^\s<>""']+)";

    public UrlDetector()
        : base("detector.url.v1", Pattern, RegexOptions.IgnoreCase)
    {
    }

    protected override DetectionFinding CreateFinding(Match match)
    {
        var group = match.Groups["url"];
        var value = group.Value.TrimEnd('.', ',', ';', ':', ')', ']', '}');
        var removed = group.Value.Length - value.Length;

        return new DetectionFinding(
            SensitiveDataCategory.Url,
            value,
            value,
            group.Index,
            group.Length - removed,
            0.98,
            Id,
            "HTTP/HTTPS URL matched.");
    }
}
