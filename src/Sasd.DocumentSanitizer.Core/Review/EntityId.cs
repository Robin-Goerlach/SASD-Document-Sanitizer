namespace Sasd.DocumentSanitizer.Core.Review;

public readonly record struct EntityId(int Value)
{
    public override string ToString() => $"entity-{Value}";
}
