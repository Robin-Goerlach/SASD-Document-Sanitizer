using System.Text.RegularExpressions;

namespace Sasd.DocumentSanitizer.Core.Detection;

public abstract class RegexDetector : IDetector
{
    private readonly Regex _regex;

    protected RegexDetector(string id, string pattern, RegexOptions options = RegexOptions.None)
    {
        Id = id;
        _regex = new Regex(
            pattern,
            options | RegexOptions.Compiled | RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(1));
    }

    public string Id { get; }

    public IReadOnlyList<DetectionFinding> Detect(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var findings = new List<DetectionFinding>();

        foreach (Match match in _regex.Matches(text))
        {
            if (!match.Success || match.Length == 0)
            {
                continue;
            }

            var finding = CreateFinding(match);

            if (finding is not null)
            {
                findings.Add(finding);
            }
        }

        return findings;
    }

    protected abstract DetectionFinding? CreateFinding(Match match);
}
