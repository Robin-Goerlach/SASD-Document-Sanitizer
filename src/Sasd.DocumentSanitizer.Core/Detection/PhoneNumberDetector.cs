using System.Text.RegularExpressions;

namespace Sasd.DocumentSanitizer.Core.Detection;

/// <summary>
/// Conservative phone-like detector. It is intentionally not enabled in the
/// default automatic pipeline until an interactive review workflow exists.
/// </summary>
public sealed class PhoneNumberDetector : RegexDetector
{
    private const string Pattern =
        @"(?<!\w)(?<phone>(?:\+\d{1,3}[\s./-]?)?(?:\(?\d{2,5}\)?[\s./-])\d(?:[\s./-]?\d){5,11})(?!\w)";

    public PhoneNumberDetector()
        : base("detector.phone.v1", Pattern)
    {
    }

    protected override DetectionFinding? CreateFinding(Match match)
    {
        var group = match.Groups["phone"];
        var digits = new string(group.Value.Where(char.IsDigit).ToArray());

        if (digits.Length is < 7 or > 15)
        {
            return null;
        }

        return new DetectionFinding(
            SensitiveDataCategory.PhoneNumber,
            group.Value,
            digits,
            group.Index,
            group.Length,
            0.72,
            Id,
            "Phone-like digit sequence with separators matched; human review required.");
    }
}
