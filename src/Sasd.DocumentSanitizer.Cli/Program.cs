using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Sanitization;
using Sasd.DocumentSanitizer.Core.Verification;

const string Version = "0.1.0-dev";

if (args.Length == 0 || args.Contains("--help", StringComparer.OrdinalIgnoreCase))
{
    PrintHelp();
    return 0;
}

if (args.Contains("--version", StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine(Version);
    return 0;
}

var inputPath = args[0];

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"Input file not found: {inputPath}");
    return 64;
}

if (!IsSupportedTextInput(inputPath))
{
    Console.Error.WriteLine("Bootstrap CLI currently accepts only .txt and .md files.");
    Console.Error.WriteLine("DOCX/PDF support is the next document-adapter milestone.");
    return 65;
}

var outputPath = GetOption(args, "--output")
    ?? Path.Combine(
        Path.GetDirectoryName(Path.GetFullPath(inputPath))!,
        $"{Path.GetFileNameWithoutExtension(inputPath)}.sanitized{Path.GetExtension(inputPath)}");

var reportPath = GetOption(args, "--report")
    ?? outputPath + ".sanitization.json";

var sourceText = await File.ReadAllTextAsync(inputPath, Encoding.UTF8);
var service = new SanitizationService(DetectionPipeline.CreateHighConfidenceDefault());
var result = service.Process(sourceText);

var report = new
{
    schemaVersion = 1,
    sanitizerVersion = Version,
    processedAtUtc = DateTimeOffset.UtcNow,
    source = new
    {
        fileName = Path.GetFileName(inputPath),
        sha256 = Sha256(sourceText)
    },
    findings = result.Findings
        .GroupBy(finding => finding.Category)
        .ToDictionary(group => group.Key.ToString(), group => group.Count()),
    replacements = result.Transformation.Replacements.Select(replacement => new
    {
        category = replacement.Category.ToString(),
        token = replacement.Token,
        detector = replacement.DetectorId
    }),
    verification = new
    {
        status = result.Verification.Status.ToString().ToUpperInvariant(),
        leakCount = result.Verification.Leaks.Count
    }
};

var reportJson = JsonSerializer.Serialize(
    report,
    new JsonSerializerOptions { WriteIndented = true });

await File.WriteAllTextAsync(reportPath, reportJson + Environment.NewLine, Encoding.UTF8);

if (result.Verification.Status == VerificationStatus.Fail)
{
    Console.Error.WriteLine("Verification FAILED. Sanitized output was not released.");
    Console.Error.WriteLine($"Audit report: {reportPath}");
    return 2;
}

await File.WriteAllTextAsync(
    outputPath,
    result.Transformation.SanitizedText,
    Encoding.UTF8);

Console.WriteLine($"PASS: {result.Findings.Count} finding(s) pseudonymized and verified.");
Console.WriteLine($"Output: {outputPath}");
Console.WriteLine($"Audit:  {reportPath}");
return 0;

static bool IsSupportedTextInput(string path)
{
    var extension = Path.GetExtension(path);

    return extension.Equals(".txt", StringComparison.OrdinalIgnoreCase) ||
           extension.Equals(".md", StringComparison.OrdinalIgnoreCase);
}

static string? GetOption(string[] values, string option)
{
    for (var index = 0; index < values.Length - 1; index++)
    {
        if (values[index].Equals(option, StringComparison.OrdinalIgnoreCase))
        {
            return values[index + 1];
        }
    }

    return null;
}

static string Sha256(string text)
{
    var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));
    return Convert.ToHexString(hash).ToLowerInvariant();
}

static void PrintHelp()
{
    Console.WriteLine(
        """
        SASD Document Sanitizer bootstrap CLI

        Usage:
          sasd-sanitize <input.txt|input.md> [--output FILE] [--report FILE]
          sasd-sanitize --version
          sasd-sanitize --help

        Current automatic high-confidence detectors:
          - e-mail address
          - IBAN with MOD-97 validation
          - IPv4/IPv6 address
          - HTTP/HTTPS URL

        Security note:
          This bootstrap is not yet a complete document anonymizer. It does not
          detect person names or inspect DOCX/PDF hidden content yet.
        """);
}
