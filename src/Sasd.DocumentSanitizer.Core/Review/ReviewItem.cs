using Sasd.DocumentSanitizer.Core.Detection;

namespace Sasd.DocumentSanitizer.Core.Review;

public sealed record ReviewItem(
    ReviewItemId Id,
    DetectionFinding Finding,
    ReviewState State,
    SanitizationAction Action,
    EntityId EntityId,
    string? ReplacementOverride = null)
{
    public bool IsTransformable =>
        State is ReviewState.Accepted or ReviewState.Changed &&
        Action != SanitizationAction.Keep;
}
