namespace Sasd.DocumentSanitizer.Core.Review;

public enum ReviewConflictType
{
    Overlap
}

public sealed record ReviewConflict(
    ReviewConflictType Type,
    ReviewItemId First,
    ReviewItemId Second);
