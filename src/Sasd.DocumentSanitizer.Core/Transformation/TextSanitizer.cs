using System.Text;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;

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
        IReadOnlyList<DetectionFinding> findings,
        PseudonymMap pseudonymMap)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(findings);
        ArgumentNullException.ThrowIfNull(pseudonymMap);

        var builder = new StringBuilder(text);
        var replacements = new List<ReplacementRecord>();

        foreach (var finding in findings.OrderByDescending(finding => finding.Start))
        {
            var token = pseudonymMap.GetOrCreate(finding);

            builder.Remove(finding.Start, finding.Length);
            builder.Insert(finding.Start, token);

            replacements.Add(
                new ReplacementRecord(
                    finding.Category,
                    token,
                    finding.Value,
                    finding.CanonicalValue,
                    finding.Start,
                    finding.Length,
                    finding.DetectorId));
        }

        replacements.Reverse();

        return new TextSanitizationResult(builder.ToString(), replacements);
    }
}
