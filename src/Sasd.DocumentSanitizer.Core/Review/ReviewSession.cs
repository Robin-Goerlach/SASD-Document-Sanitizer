using Sasd.DocumentSanitizer.Core.Detection;

namespace Sasd.DocumentSanitizer.Core.Review;

public sealed class ReviewSession
{
    private readonly IReadOnlyList<ReviewItem> _items;

    private ReviewSession(IReadOnlyList<ReviewItem> items)
    {
        _items = items;
    }

    public IReadOnlyList<ReviewItem> Items => _items;

    public IReadOnlyList<ReviewConflict> Conflicts => FindConflicts(_items);

    public static ReviewSession Create(IReadOnlyList<DetectionFinding> findings)
    {
        ArgumentNullException.ThrowIfNull(findings);

        var entityIds = new Dictionary<(SensitiveDataCategory Category, string CanonicalValue), EntityId>();
        var nextEntityId = 1;
        var items = new List<ReviewItem>(findings.Count);

        for (var index = 0; index < findings.Count; index++)
        {
            var finding = findings[index];
            var key = (finding.Category, finding.CanonicalValue);

            if (!entityIds.TryGetValue(key, out var entityId))
            {
                entityId = new EntityId(nextEntityId++);
                entityIds.Add(key, entityId);
            }

            items.Add(
                new ReviewItem(
                    new ReviewItemId(index + 1),
                    finding,
                    ReviewState.Unreviewed,
                    SanitizationAction.Keep,
                    entityId));
        }

        return new ReviewSession(items);
    }

    public ReviewSession Accept(
        ReviewItemId id,
        SanitizationAction action = SanitizationAction.Pseudonymize) =>
        UpdateItem(
            id,
            item => item with
            {
                State = ReviewState.Accepted,
                Action = action,
                ReplacementOverride = null
            });

    public ReviewSession Reject(ReviewItemId id) =>
        UpdateItem(
            id,
            item => item with
            {
                State = ReviewState.Rejected,
                Action = SanitizationAction.Keep,
                ReplacementOverride = null
            });

    public ReviewSession Change(
        ReviewItemId id,
        SanitizationAction action,
        string? replacementOverride = null) =>
        UpdateItem(
            id,
            item => item with
            {
                State = ReviewState.Changed,
                Action = action,
                ReplacementOverride = replacementOverride
            });

    public ReviewSession Merge(params ReviewItemId[] ids)
    {
        ArgumentNullException.ThrowIfNull(ids);

        if (ids.Length < 2)
        {
            throw new ArgumentException("At least two review items are required for merge.", nameof(ids));
        }

        var selected = ids.Select(GetRequired).ToArray();

        if (selected.Select(item => item.Finding.Category).Distinct().Count() != 1)
        {
            throw new InvalidOperationException("Only findings of the same category can be merged.");
        }

        var target = selected.Min(item => item.EntityId.Value);
        var selectedIds = ids.ToHashSet();

        return new ReviewSession(
            _items
                .Select(item => selectedIds.Contains(item.Id)
                    ? item with { EntityId = new EntityId(target), State = MarkChanged(item.State) }
                    : item)
                .ToArray());
    }

    public ReviewSession Split(ReviewItemId id)
    {
        var item = GetRequired(id);
        var nextEntity = _items.Count == 0 ? 1 : _items.Max(existing => existing.EntityId.Value) + 1;

        return UpdateItem(
            id,
            _ => item with
            {
                EntityId = new EntityId(nextEntity),
                State = MarkChanged(item.State)
            });
    }

    public ReviewItem GetRequired(ReviewItemId id) =>
        _items.FirstOrDefault(item => item.Id == id)
        ?? throw new KeyNotFoundException($"Review item '{id}' does not exist.");

    private ReviewSession UpdateItem(
        ReviewItemId id,
        Func<ReviewItem, ReviewItem> update)
    {
        ArgumentNullException.ThrowIfNull(update);
        _ = GetRequired(id);

        return new ReviewSession(
            _items
                .Select(item => item.Id == id ? update(item) : item)
                .ToArray());
    }

    private static ReviewState MarkChanged(ReviewState current) =>
        current == ReviewState.Rejected
            ? ReviewState.Rejected
            : ReviewState.Changed;

    private static IReadOnlyList<ReviewConflict> FindConflicts(
        IReadOnlyList<ReviewItem> items)
    {
        var conflicts = new List<ReviewConflict>();

        for (var firstIndex = 0; firstIndex < items.Count; firstIndex++)
        {
            var first = items[firstIndex];

            for (var secondIndex = firstIndex + 1; secondIndex < items.Count; secondIndex++)
            {
                var second = items[secondIndex];

                if (first.Finding.Start < second.Finding.End &&
                    second.Finding.Start < first.Finding.End)
                {
                    conflicts.Add(
                        new ReviewConflict(
                            ReviewConflictType.Overlap,
                            first.Id,
                            second.Id));
                }
            }
        }

        return conflicts;
    }
}
