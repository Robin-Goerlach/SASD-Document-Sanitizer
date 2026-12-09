using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace Sasd.DocumentSanitizer.Core.Detection;

public sealed class IpAddressDetector : RegexDetector
{
    private const string Pattern =
        @"(?<![A-F0-9:.])(?<ip>(?:\d{1,3}\.){3}\d{1,3}|(?:[A-F0-9]{0,4}:){2,7}[A-F0-9]{0,4})(?![A-F0-9:.])";

    public IpAddressDetector()
        : base("detector.ip.v1", Pattern, RegexOptions.IgnoreCase)
    {
    }

    protected override DetectionFinding? CreateFinding(Match match)
    {
        var group = match.Groups["ip"];

        if (!IPAddress.TryParse(group.Value, out var address))
        {
            return null;
        }

        if (address.AddressFamily is not (AddressFamily.InterNetwork or AddressFamily.InterNetworkV6))
        {
            return null;
        }

        return new DetectionFinding(
            SensitiveDataCategory.IpAddress,
            group.Value,
            address.ToString(),
            group.Index,
            group.Length,
            0.995,
            Id,
            "Value parsed successfully as an IPv4 or IPv6 address.");
    }
}
