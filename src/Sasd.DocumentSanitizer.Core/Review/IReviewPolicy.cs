namespace Sasd.DocumentSanitizer.Core.Review;

public interface IReviewPolicy
{
    ReviewSession Apply(ReviewSession session);
}
