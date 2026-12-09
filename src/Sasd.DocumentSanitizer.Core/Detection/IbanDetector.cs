using System.Text.RegularExpressions;

namespace Sasd.DocumentSanitizer.Core.Detection;

public sealed class IbanDetector : RegexDetector
{
    private const string Pattern =
        @"(?<![A-Z0-9])(?<iban>[A-Z]{2}\d{2}(?:\s?[A-Z0-9]){11,30})(?![A-Z0-9])";

    public IbanDetector()
        : base("detector.iban.v1", Pattern, RegexOptions.IgnoreCase)
    {
    }

    protected override DetectionFinding? CreateFinding(Match match)
    {
        var group = match.Groups["iban"];
        var canonical = new string(group.Value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();

        if (canonical.Length is < 15 or > 34 || !HasValidChecksum(canonical))
        {
            return null;
        }

        return new DetectionFinding(
            SensitiveDataCategory.Iban,
            group.Value,
            canonical,
            group.Index,
            group.Length,
            1.0,
            Id,
            "IBAN syntax matched and MOD-97 checksum is valid.");
    }

    internal static bool HasValidChecksum(string iban)
    {
        if (iban.Length < 4)
        {
            return false;
        }

        var rearranged = iban[4..] + iban[..4];
        var remainder = 0;

        foreach (var ch in rearranged)
        {
            if (char.IsDigit(ch))
            {
                remainder = ((remainder * 10) + (ch - '0')) % 97;
                continue;
            }

            if (ch is < 'A' or > 'Z')
            {
                return false;
            }

            var numeric = ch - 'A' + 10;
            remainder = ((remainder * 10) + (numeric / 10)) % 97;
            remainder = ((remainder * 10) + (numeric % 10)) % 97;
        }

        return remainder == 1;
    }
}
