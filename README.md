# SASD Document Sanitizer

Local-first privacy gateway for documents. The goal is to detect and pseudonymize sensitive data, sanitize hidden content and metadata, preserve AI-relevant context, and verify exported files for residual leaks before external processing.

## Status

**Early development / 0.2.0-dev.**

The repository contains a dependency-light .NET 8 core, review model, CLI and the first fail-closed DOCX package inspector.

Current automatic high-confidence detection:

- e-mail addresses;
- IBAN with MOD-97 checksum validation;
- IPv4/IPv6 addresses;
- HTTP/HTTPS URLs.

The review domain now separates detection from decisions and supports immutable decisions plus entity **merge/split**. This is the basis for later person-name resolution.

DOCX/DOCM inspection currently inventories OOXML package content and detects risky features including:

- metadata;
- comments;
- tracked changes;
- hidden-text formatting;
- Custom XML;
- external relationships;
- embedded objects;
- macros;
- digital signatures.

The DOCX command is deliberately inspection-only at this stage. It does not yet rewrite Word files or claim that they are safe.

## Safety model

1. **Local first** – core processing must not depend on cloud services.
2. **Fail closed** – errors or incomplete parsing must not produce a green/safe result.
3. **Verify after transform** – produced output is checked for residual original values instead of trusting transformation success.
4. **Review before ambiguity** – uncertain entities such as person names are not silently auto-replaced.

## Projects

- `Sasd.DocumentSanitizer.Core` – detection, review, entity identity, pseudonymization, transformation and verification.
- `Sasd.DocumentSanitizer.Documents.Docx` – OOXML package inventory and DOCX risk inspection.
- `Sasd.DocumentSanitizer.Cli` – executable integration surface.
- `Sasd.DocumentSanitizer.Core.Tests` – tests for the security-critical core and document inspection.

## Build

Requires .NET 8 SDK.

```bash
dotnet restore SASD.DocumentSanitizer.sln
dotnet build SASD.DocumentSanitizer.sln --configuration Release
dotnet test SASD.DocumentSanitizer.sln --configuration Release
```

## Text bootstrap

```bash
dotnet run --project src/Sasd.DocumentSanitizer.Cli -- sanitize-text contract.txt
```

This creates a sanitized working copy and a PII-free summary audit report. If verification fails, the sanitized output is not released.

## DOCX inspection

```bash
dotnet run --project src/Sasd.DocumentSanitizer.Cli -- inspect-docx contract.docx
```

The report intentionally contains counts and package locations, not the detected sensitive values themselves. An incomplete parse returns a failure status and must not be interpreted as a safe document.

## Documentation

See [docs/README.md](docs/README.md), especially:

- [Lastenheft](docs/SASD-Document-Sanitizer-Lastenheft.md)
- [Market and feature analysis](docs/SASD-Document-Sanitizer-Markt-und-Funktionsanalyse.md)
- [Bootstrap architecture](docs/ARCHITECTURE.md)

## License

See [LICENSE](LICENSE).
