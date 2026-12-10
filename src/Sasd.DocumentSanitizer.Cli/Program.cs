using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Sasd.DocumentSanitizer.Core.Detection;
using Sasd.DocumentSanitizer.Core.Sanitization;
using Sasd.DocumentSanitizer.Core.Verification;
using Sasd.DocumentSanitizer.Documents.Docx;

const string Version = "0.2.0-dev";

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

if (args[0].Equals("inspect-docx", StringComparison.OrdinalIgnoreCase))
{
    return await InspectDocxAsync(args[1..]);
}

if (args[0].Equals("sanitize-text", StringComparison.OrdinalIgnoreCase))
{
    return await SanitizeTextAsync(args[1..]);
}

// Backward-compatible bootstrap behavior: a direct path means sanitize-text.
return await SanitizeTextAsync(args);

static async Task<int> SanitizeTextAsync(string[] commandArgs)
{
    if (commandArgs.Length == 0)
    {
        Console.Error.WriteLine("Missing input file.");
        return 64;
    }

    var inputPath = commandArgs[0];

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"Input file not found: {inputPath}");
        return 64;
    }

    if (!IsSupportedTextInput(inputPath))
    {
        Console.Error.WriteLine("Text sanitization currently accepts only .txt and .md files.");
        return 65;
    }

    var outputPath = GetOption(commandArgs, "--output")
        ?? Path.Combine(
            Path.GetDirectoryName(Path.GetFullPath(inputPath))!,
            $"{Path.GetFileNameWithoutExtension(inputPath)}.sanitized{Path.GetExtension(inputPath)}");

    var reportPath = GetOption(commandArgs, "--report")
        ?? outputPath + ".sanitization.json";

    var sourceText = await File.ReadAllTextAsync(inputPath, Encoding.UTF8);
    var service = new SanitizationService(DetectionPipeline.CreateHighConfidenceDefault());
    var result = service.Process(sourceText);

    var report = new
    {
        schemaVersion = 1,
        sanitizerVersion = Version,
        mode = "sanitize-text",
        processedAtUtc = DateTimeOffset.UtcNow,
        source = new
        {
            fileName = Path.GetFileName(inputPath),
            sha256 = Sha256(sourceText)
        },
        findings = result.Findings
            .GroupBy(finding => finding.Category)
            .ToDictionary(group => group.Key.ToString(), group => group.Count()),
        review = result.Review.Items
            .GroupBy(item => item.State)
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

    await WriteJsonAsync(reportPath, report);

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
}

static async Task<int> InspectDocxAsync(string[] commandArgs)
{
    if (commandArgs.Length == 0)
    {
        Console.Error.WriteLine("Missing DOCX/DOCM input file.");
        return 64;
    }

    var inputPath = commandArgs[0];

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"Input file not found: {inputPath}");
        return 64;
    }

    var extension = Path.GetExtension(inputPath);

    if (!extension.Equals(".docx", StringComparison.OrdinalIgnoreCase) &&
        !extension.Equals(".docm", StringComparison.OrdinalIgnoreCase))
    {
        Console.Error.WriteLine("DOCX inspection accepts .docx and .docm files.");
        return 65;
    }

    var reportPath = GetOption(commandArgs, "--report")
        ?? inputPath + ".inspection.json";

    await using var stream = File.OpenRead(inputPath);
    var service = new DocxAnalysisService(
        DetectionPipeline.CreateHighConfidenceDefault());
    var result = service.Analyze(stream);

    var report = new
    {
        schemaVersion = 1,
        sanitizerVersion = Version,
        mode = "inspect-docx",
        processedAtUtc = DateTimeOffset.UtcNow,
        source = new
        {
            fileName = Path.GetFileName(inputPath),
            sha256 = Sha256File(inputPath)
        },
        inspection = new
        {
            complete = result.Inspection.IsComplete,
            features = result.Inspection.Features.ToString(),
            partCount = result.Inspection.Parts.Count,
            externalRelationshipCount = result.Inspection.ExternalTargets.Count,
            errors = result.Inspection.Errors
        },
        findings = result.Findings
            .GroupBy(finding => new { finding.PartPath, finding.PartKind })
            .Select(group => new
            {
                part = group.Key.PartPath,
                kind = group.Key.PartKind.ToString(),
                categories = group
                    .GroupBy(item => item.Finding.Category)
                    .ToDictionary(
                        category => category.Key.ToString(),
                        category => category.Count())
            })
            .OrderBy(item => item.part)
    };

    await WriteJsonAsync(reportPath, report);

    if (!result.Inspection.IsComplete)
    {
        Console.Error.WriteLine("DOCX inspection INCOMPLETE. No safety conclusion is permitted.");
        Console.Error.WriteLine($"Report: {reportPath}");
        return 2;
    }

    Console.WriteLine(
        $"Inspection complete: {result.Findings.Count} high-confidence finding(s) across {result.Inspection.Parts.Count} package part(s).");
    Console.WriteLine($"Features: {result.Inspection.Features}");
    Console.WriteLine("This command reports inspection results only; it does not declare the document safe.");
    Console.WriteLine($"Report: {reportPath}");
    return 0;
}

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

static string Sha256File(string path)
{
    using var stream = File.OpenRead(path);
    var hash = SHA256.HashData(stream);
    return Convert.ToHexString(hash).ToLowerInvariant();
}

static async Task WriteJsonAsync(string path, object value)
{
    var json = JsonSerializer.Serialize(
        value,
        new JsonSerializerOptions { WriteIndented = true });

    await File.WriteAllTextAsync(
        path,
        json + Environment.NewLine,
        Encoding.UTF8);
}

static void PrintHelp()
{
    Console.WriteLine(
        """
        SASD Document Sanitizer development CLI

        Usage:
          sasd-sanitize sanitize-text <input.txt|input.md> [--output FILE] [--report FILE]
          sasd-sanitize inspect-docx <input.docx|input.docm> [--report FILE]
          sasd-sanitize <input.txt|input.md> [--output FILE] [--report FILE]
          sasd-sanitize --version
          sasd-sanitize --help

        Current automatic high-confidence detectors:
          - e-mail address
          - IBAN with MOD-97 validation
          - IPv4/IPv6 address
          - HTTP/HTTPS URL

        inspect-docx:
          Inventories OOXML package parts and reports risky features such as
          comments, tracked changes, hidden-text formatting, metadata, Custom XML,
          external relationships, embedded objects, macros and signatures.
          It does not modify the document and does not declare it safe.

        Security note:
          Person-name/entity review and DOCX rewriting are still under development.
        """);
}
