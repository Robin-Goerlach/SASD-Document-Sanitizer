using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Transformation;

namespace Sasd.DocumentSanitizer.Core.Verification;

public enum VerificationStatus
{
    Pass,
    Warn,
    Fail
}

public sealed record LeakFinding(
    SensitiveDataCategory Category,
    string Token,
    string VerificationRule);

public sealed record VerificationResult(
    VerificationStatus Status,
    IReadOnlyList<LeakFinding> Leaks);

public sealed class LeakVerifier
{
    public VerificationResult Verify(
        string sanitizedText,
        IReadOnlyList<ReplacementRecord> replacements)
    {
        ArgumentNullException.ThrowIfNull(sanitizedText);
        ArgumentNullException.ThrowIfNull(replacements);

        var leaks = new List<LeakFinding>();

        foreach (var replacement in replacements)
        {
            if (ContainsOriginal(sanitizedText, replacement))
            {
                leaks.Add(
                    new LeakFinding(
                        replacement.Category,
                        replacement.Token,
                        "Original value is still present in produced output."));
            }
        }

        return leaks.Count == 0
            ? new VerificationResult(VerificationStatus.Pass, Array.Empty<LeakFinding>())
            : new VerificationResult(VerificationStatus.Fail, leaks);
    }

    private static bool ContainsOriginal(string text, ReplacementRecord replacement)
    {
        if (replacement.OriginalValue.Length >= 4 &&
            text.Contains(replacement.OriginalValue, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (replacement.Category == SensitiveDataCategory.Iban)
        {
            var compactText = new string(text.Where(char.IsLetterOrDigit).ToArray());

            return compactText.Contains(
                replacement.CanonicalValue,
                StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
}
