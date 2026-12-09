using Sasd.DocumentSanitizer.Core.Detection;

namespace Sasd.DocumentSanitizer.Core.Pseudonymization;

public sealed class PseudonymMap
{
    private readonly Dictionary<(SensitiveDataCategory Category, string CanonicalValue), string> _tokens = new();
    private readonly Dictionary<SensitiveDataCategory, int> _counters = new();

    public string GetOrCreate(DetectionFinding finding)
    {
        ArgumentNullException.ThrowIfNull(finding);

        var key = (finding.Category, finding.CanonicalValue);

        if (_tokens.TryGetValue(key, out var existing))
        {
            return existing;
        }

        var next = _counters.TryGetValue(finding.Category, out var current)
            ? checked(current + 1)
            : 1;

        _counters[finding.Category] = next;

        var prefix = finding.Category switch
        {
            SensitiveDataCategory.Email => "EMAIL",
            SensitiveDataCategory.PhoneNumber => "PHONE",
            SensitiveDataCategory.Iban => "IBAN",
            SensitiveDataCategory.IpAddress => "IP_ADDRESS",
            SensitiveDataCategory.Url => "URL",
            SensitiveDataCategory.Date => "DATE",
            SensitiveDataCategory.Person => "PERSON",
            SensitiveDataCategory.Organization => "ORGANISATION",
            SensitiveDataCategory.Address => "ADDRESS",
            SensitiveDataCategory.Identifier => "IDENTIFIER",
            _ => "SENSITIVE"
        };

        var token = $"[{prefix}_{next}]";
        _tokens.Add(key, token);
        return token;
    }

    public IReadOnlyDictionary<(SensitiveDataCategory Category, string CanonicalValue), string> Entries => _tokens;
}
