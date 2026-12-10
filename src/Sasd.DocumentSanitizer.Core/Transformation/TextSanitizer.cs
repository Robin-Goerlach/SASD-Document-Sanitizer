using System.Text;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;
using Sasd.DocumentSanitizer.Core.Review;

namespace Sasd.DocumentSanitizer.Core.Transformation;

public sealed record ReplacementRecord(
    SensitiveDataCategory Category,
    string Token,
    string OriginalValue,
    string CanonicalValue,
    int OriginalStart,
    int OriginalLength,
    string DetectorId);

public sealed record TextSanitizationResult(
    string SanitizedText,
    IReadOnlyList<ReplacementRecord> Replacements);

public sealed class TextSanitizer
{
    public TextSanitizationResult Sanitize(
        string text,
        ReviewSession review,
        PseudonymMap pseudonymMap)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(review);
        ArgumentNullException.ThrowIfNull(pseudonymMap);

        var builder = new StringBuilder(text);
        var replacements = new List<ReplacementRecord>();

        foreach (var item in review.Items
                     .Where(item => item.IsTransformable)
                     .OrderByDescending(item => item.Finding.Start))
        {
            var finding = item.Finding;
            var replacement = CreateReplacement(item, pseudonymMap);

            builder.Remove(finding.Start, finding.Length);
            builder.Insert(finding.Start, replacement);

            replacements.Add(
                new ReplacementRecord(
                    finding.Category,
                    replacement,
                    finding.Value,
                    finding.CanonicalValue,
                    finding.Start,
                    finding.Length,
                    finding.DetectorId));
        }

        replacements.Reverse();

        return new TextSanitizationResult(builder.ToString(), replacements);
    }

    private static string CreateReplacement(
        ReviewItem item,
        PseudonymMap pseudonymMap)
    {
        if (!string.IsNullOrWhiteSpace(item.ReplacementOverride))
        {
            return item.ReplacementOverride;
        }

        return item.Action switch
        {
            SanitizationAction.Pseudonymize =>
                pseudonymMap.GetOrCreate(item.Finding, item.EntityId),
            SanitizationAction.Remove =>
                string.Empty,
            SanitizationAction.Redact =>
                "[REDACTED]",
            SanitizationAction.Keep =>
                item.Finding.Value,
            _ =>
                throw new ArgumentOutOfRangeException(
                    nameof(item.Action),
                    item.Action,
                    "Unknown sanitization action.")
        };
    }
}
