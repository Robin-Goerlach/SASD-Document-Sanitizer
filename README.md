# SASD Document Sanitizer

Local-first privacy gateway for documents. The goal is to detect and pseudonymize sensitive data, sanitize hidden content and metadata, preserve AI-relevant context, and verify exported files for residual leaks before external processing.

## Status

**Early development / bootstrap (0.1.0-dev).**

The repository now contains the first dependency-light .NET 8 core and CLI proof of concept.

Current automatic high-confidence detection:

- e-mail addresses;
- IBAN with MOD-97 checksum validation;
- IPv4/IPv6 addresses;
- HTTP/HTTPS URLs.

The current bootstrap processes UTF-8 `.txt` and `.md` files. It does **not** yet claim complete document anonymization. Person-name/entity resolution, DOCX/PDF hidden-content inspection, OCR and the interactive review UI are planned milestones.

## Safety model

The project follows three core rules:

1. **Local first** – core processing must not depend on cloud services.
2. **Fail closed** – errors or failed verification must not produce a green/safe result.
3. **Verify after transform** – the produced output is checked for residual original values instead of trusting transformation success.

## Projects

- `Sasd.DocumentSanitizer.Core` – detection, pseudonymization, transformation and verification.
- `Sasd.DocumentSanitizer.Cli` – first executable integration surface.
- `Sasd.DocumentSanitizer.Core.Tests` – unit tests for the security-critical core.

## Build

Requires .NET 8 SDK.

```bash
dotnet restore SASD.DocumentSanitizer.sln
dotnet build SASD.DocumentSanitizer.sln --configuration Release
dotnet test SASD.DocumentSanitizer.sln --configuration Release
```

## Bootstrap CLI

```bash
dotnet run --project src/Sasd.DocumentSanitizer.Cli -- contract.txt
```

This creates a sanitized working copy and a PII-free summary audit report. If verification fails, the sanitized output is not released.

## Documentation

See [docs/README.md](docs/README.md), especially:

- [Lastenheft](docs/SASD-Document-Sanitizer-Lastenheft.md)
- [Market and feature analysis](docs/SASD-Document-Sanitizer-Markt-und-Funktionsanalyse.md)
- [Bootstrap architecture](docs/ARCHITECTURE.md)

## License

See [LICENSE](LICENSE).
