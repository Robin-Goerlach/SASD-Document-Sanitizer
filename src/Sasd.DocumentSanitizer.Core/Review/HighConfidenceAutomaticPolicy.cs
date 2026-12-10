namespace Sasd.DocumentSanitizer.Core.Review;

/// <summary>
/// Automatic policy for the bootstrap detector set. It only operates on
/// detections that have already been selected by the high-confidence pipeline.
/// </summary>
public sealed class HighConfidenceAutomaticPolicy : IReviewPolicy
{
    public ReviewSession Apply(ReviewSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        var current = session;
        var acceptedRanges = new List<(int Start, int End)>();

        // When deterministic candidates overlap, prefer the larger span first.
        // This is privacy-conservative: a URL containing an IP address is
        // replaced as one URL instead of leaving the surrounding URL intact.
        foreach (var item in session.Items
                     .OrderByDescending(item => item.Finding.Length)
                     .ThenByDescending(item => item.Finding.Confidence)
                     .ThenBy(item => item.Finding.Start))
        {
            var start = item.Finding.Start;
            var end = item.Finding.End;
            var overlapsAccepted = acceptedRanges.Any(range =>
                start < range.End && range.Start < end);

            if (overlapsAccepted)
            {
                current = current.Reject(item.Id);
                continue;
            }

            current = current.Accept(item.Id, SanitizationAction.Pseudonymize);
            acceptedRanges.Add((start, end));
        }

        return current;
    }
}
