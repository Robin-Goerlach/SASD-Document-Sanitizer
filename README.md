# SASD Document Sanitizer

Local-first privacy gateway for documents. The goal is to detect and pseudonymize sensitive data, sanitize hidden content and metadata, preserve AI-relevant context, and verify exported files for residual leaks before external processing.

## Status

**Early development / 0.3.0-dev.**

The repository contains a dependency-light .NET 8 core, immutable review model, CLI, fail-closed DOCX package inspection and a verified DOCX sanitization pipeline with comment removal and conservative tracked-change normalization.

Current automatic high-confidence detection:

- e-mail addresses;
- IBAN with MOD-97 checksum validation;
- IPv4/IPv6 addresses;
- HTTP/HTTPS URLs.

The review domain separates detection from decisions and supports immutable decisions, overlap conflicts and entity **merge/split**. This is the basis for later person-name resolution.

DOCX/DOCM inspection inventories OOXML package content and detects risky features including:

- metadata;
- comments;
- tracked changes;
- hidden-text formatting;
- Custom XML;
- external relationships;
- embedded objects;
- macros;
- digital signatures.

The analyzer reconstructs paragraph text across Word runs so a sensitive value split across multiple `<w:r>` elements is still detectable.

## Safety model

1. **Local first** – core processing must not depend on cloud services.
2. **Fail closed** – errors or incomplete parsing must not produce a green/safe result.
3. **Verify after transform** – produced output is re-opened and inspected instead of trusting transformation success.
4. **Dual verification** – exported DOCX is checked both with the detector pipeline and against the exact original values that were replaced.
5. **Review before ambiguity** – uncertain entities such as person names are not silently auto-replaced.
6. **No source overwrite** – input and approved output must be distinct files.

## Projects

- `Sasd.DocumentSanitizer.Core` – detection, review, entity identity, pseudonymization, transformation and verification.
- `Sasd.DocumentSanitizer.Documents.Docx` – OOXML inspection, logical-text reconstruction, transformation and post-export verification.
- `Sasd.DocumentSanitizer.Cli` – executable integration surface.
- `Sasd.DocumentSanitizer.Core.Tests` – tests for the security-critical core and document pipeline.

## Build

Requires .NET 8 SDK.

```bash
dotnet restore SASD.DocumentSanitizer.sln
dotnet build SASD.DocumentSanitizer.sln --configuration Release
dotnet test SASD.DocumentSanitizer.sln --configuration Release
```

## Text sanitization

```bash
dotnet run --project src/Sasd.DocumentSanitizer.Cli -- sanitize-text contract.txt
```

This creates a sanitized working copy and a PII-free summary audit report. If verification fails, the sanitized output is not released.

## DOCX inspection

```bash
dotnet run --project src/Sasd.DocumentSanitizer.Cli -- inspect-docx contract.docx
```

The report intentionally contains counts and package locations, not the detected sensitive values themselves. An incomplete parse returns a failure status and must not be interpreted as a safe document.

## DOCX sanitization

```bash
dotnet run --project src/Sasd.DocumentSanitizer.Cli -- sanitize-docx contract.docx
```

Current DOCX transformation is deliberately conservative:

- only findings that can be mapped to an individual XML text node are rewritten;
- a shared pseudonym map keeps repeated values consistent;
- the produced package is closed and re-opened;
- paragraph text is reconstructed across Word runs during verification;
- residual high-confidence findings cause `FAIL`;
- any replaced original value found again causes `FAIL`;
- comment package parts, comment markers, comment relationships and comment content-type entries are removed by default;
- simple `w:ins` / `w:moveTo` revisions are accepted and simple `w:del` / `w:moveFrom` revisions removed;
- unsupported revision forms, hidden-text formatting, Custom XML, external relationships, embedded objects, macros or signatures still cause `WARN`;
- the CLI runs fail-closed and discards both `WARN` and `FAIL` temporary outputs.

This means the writer does **not** silently claim support for document features that have not yet received dedicated sanitizers.

## Current limitations

The current development version does not yet provide:

- person-name or address NER;
- interactive review UI;
- advanced tracked-change forms, hidden text, Custom XML, external relationships, embedded objects, macros and signatures;
- OCR;
- PDF transformation;
- encrypted reversible mapping vault.

## Documentation

See [docs/README.md](docs/README.md), especially:

- [Lastenheft](docs/SASD-Document-Sanitizer-Lastenheft.md)
- [Market and feature analysis](docs/SASD-Document-Sanitizer-Markt-und-Funktionsanalyse.md)
- [Architecture](docs/ARCHITECTURE.md)

## License

See [LICENSE](LICENSE).
