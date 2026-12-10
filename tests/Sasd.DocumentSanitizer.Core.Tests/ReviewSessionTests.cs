using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Pseudonymization;
using Sasd.DocumentSanitizer.Core.Review;
using Sasd.DocumentSanitizer.Core.Transformation;
using Xunit;

namespace Sasd.DocumentSanitizer.Core.Tests;

public sealed class ReviewSessionTests
{
    [Fact]
    public void Create_GroupsExactCanonicalMatchesIntoSameEntity()
    {
        var findings = new[]
        {
            Finding(SensitiveDataCategory.Email, "Robin@Example.org", "robin@example.org", 0),
            Finding(SensitiveDataCategory.Email, "robin@example.org", "robin@example.org", 25)
        };

        var session = ReviewSession.Create(findings);

        Assert.Equal(session.Items[0].EntityId, session.Items[1].EntityId);
        Assert.All(session.Items, item => Assert.Equal(ReviewState.Unreviewed, item.State));
    }

    [Fact]
    public void Merge_AssignsSameEntityToDistinctFindingsOfSameCategory()
    {
        var session = ReviewSession.Create(
            new[]
            {
                Finding(SensitiveDataCategory.Person, "Peter Müller", "peter müller", 0),
                Finding(SensitiveDataCategory.Person, "Herr Müller", "herr müller", 20)
            });

        var merged = session.Merge(session.Items[0].Id, session.Items[1].Id);

        Assert.Equal(merged.Items[0].EntityId, merged.Items[1].EntityId);
        Assert.All(merged.Items, item => Assert.Equal(ReviewState.Changed, item.State));
    }

    [Fact]
    public void Merge_RejectsDifferentCategories()
    {
        var session = ReviewSession.Create(
            new[]
            {
                Finding(SensitiveDataCategory.Person, "Peter Müller", "peter müller", 0),
                Finding(SensitiveDataCategory.Organization, "Müller GmbH", "müller gmbh", 20)
            });

        Assert.Throws<InvalidOperationException>(
            () => session.Merge(session.Items[0].Id, session.Items[1].Id));
    }

    [Fact]
    public void Split_AssignsFreshEntity()
    {
        var session = ReviewSession.Create(
            new[]
            {
                Finding(SensitiveDataCategory.Email, "a@example.org", "same", 0),
                Finding(SensitiveDataCategory.Email, "b@example.org", "same", 20)
            });

        Assert.Equal(session.Items[0].EntityId, session.Items[1].EntityId);

        var split = session.Split(session.Items[1].Id);

        Assert.NotEqual(split.Items[0].EntityId, split.Items[1].EntityId);
    }

    [Fact]
    public void TextSanitizer_TransformsOnlyReviewedItems()
    {
        const string text = "Peter Müller writes to peter@example.org.";
        var findings = new[]
        {
            Finding(SensitiveDataCategory.Person, "Peter Müller", "peter müller", 0),
            Finding(SensitiveDataCategory.Email, "peter@example.org", "peter@example.org", 23)
        };

        var session = ReviewSession.Create(findings);
        session = session.Accept(session.Items[0].Id, SanitizationAction.Pseudonymize);
        session = session.Reject(session.Items[1].Id);

        var result = new TextSanitizer().Sanitize(text, session, new PseudonymMap());

        Assert.Contains("[PERSON_1]", result.SanitizedText);
        Assert.Contains("peter@example.org", result.SanitizedText);
    }

    [Fact]
    public void MergedItems_UseSamePseudonymToken()
    {
        const string text = "Peter Müller met Herr Müller.";
        var findings = new[]
        {
            Finding(SensitiveDataCategory.Person, "Peter Müller", "peter müller", 0),
            Finding(SensitiveDataCategory.Person, "Herr Müller", "herr müller", 17)
        };

        var session = ReviewSession.Create(findings);
        session = session.Merge(session.Items[0].Id, session.Items[1].Id);
        session = session.Accept(session.Items[0].Id);
        session = session.Accept(session.Items[1].Id);

        var result = new TextSanitizer().Sanitize(text, session, new PseudonymMap());

        Assert.Equal("[PERSON_1] met [PERSON_1].", result.SanitizedText);
    }

    private static DetectionFinding Finding(
        SensitiveDataCategory category,
        string value,
        string canonical,
        int start) =>
        new(
            category,
            value,
            canonical,
            start,
            value.Length,
            0.9,
            "test",
            "test");
}
