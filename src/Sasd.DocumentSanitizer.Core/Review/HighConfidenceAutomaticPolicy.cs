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

        foreach (var item in session.Items)
        {
            current = current.Accept(item.Id, SanitizationAction.Pseudonymize);
        }

        return current;
    }
}
