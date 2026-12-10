namespace Sasd.DocumentSanitizer.Core.Review;

public readonly record struct ReviewItemId(int Value)
{
    public override string ToString() => $"finding-{Value}";
}
