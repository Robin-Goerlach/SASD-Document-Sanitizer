# SASD Document Sanitizer – Bootstrap Architecture

**Status:** Phase 0/1 working architecture  
**Target runtime:** .NET 8  
**Principle:** local-first, fail-closed, verify-after-transform

## 1. Trust boundaries

The application deliberately separates five responsibilities:

1. **Extraction** – obtain content from an input format.
2. **Detection** – identify candidate sensitive entities.
3. **Review/Policy** – decide what should happen to each entity.
4. **Transformation** – create a new working copy.
5. **Verification** – inspect the produced output independently.

The verifier must not simply consume a boolean such as `TransformationSucceeded`. It must inspect the actual produced representation.

## 2. Current bootstrap

The first committed implementation works on UTF-8 text and Markdown only.

```text
Text input
   ↓
DetectionPipeline
   ├── EmailDetector
   ├── IbanDetector + MOD-97
   ├── IpAddressDetector
   └── UrlDetector
   ↓
PseudonymMap
   ↓
TextSanitizer
   ↓
LeakVerifier
   ↓
PASS / FAIL
```

A conservative `PhoneNumberDetector` exists but is intentionally **not** included in the automatic default pipeline. Phone numbers are less deterministic and should become default only when the review workflow is available.

## 3. Why no automatic person-name replacement yet?

Person names require more than pattern matching:

- ambiguous words and surnames;
- titles and grammatical variants;
- multiple people with the same surname;
- references such as “Herr Müller” or “der Vermieter”;
- entity merging and splitting;
- confidence and human review.

Automatically replacing names before the review model exists would create a false sense of safety.

## 4. Verification in V0.1

The bootstrap verifier checks whether values that were transformed still occur in the produced text. IBANs are additionally checked in compact form so that whitespace formatting cannot hide a leak.

This is only the first verification layer.

The planned document-level verifier will later:

- reopen the exported file from bytes/on-disk form;
- enumerate DOCX/PDF container components;
- inspect metadata, headers, footers, comments and revisions;
- scan embedded text representations;
- report PASS/WARN/FAIL;
- refuse a green status when parsing is incomplete.

## 5. Planned project boundaries

```text
Sasd.DocumentSanitizer.Core
    domain records
    detectors
    pseudonymization
    transformation contracts
    verification contracts

Sasd.DocumentSanitizer.Documents.Docx     (planned)
    extraction
    transformation
    package inventory
    metadata sanitization

Sasd.DocumentSanitizer.Documents.Pdf      (planned)
    extraction
    rendering/OCR adapters
    PDF hidden-content inventory

Sasd.DocumentSanitizer.App                (planned)
    review UI
    profiles
    entity merge/split
    user decisions

Sasd.DocumentSanitizer.Cli
    automation and early integration testing
```

## 6. Security invariants

- Never overwrite the source.
- Never mark an output safe after an exception or partial parse.
- Do not persist plaintext sensitive values in ordinary logs.
- Keep reversible mappings separate from sanitized output.
- Prefer deterministic validation (e.g. IBAN checksum) where possible.
- Any external/AI integration must be optional and outside the core trust boundary.
- A later `VERIFIED` status must mean the **exported artifact** was checked, not merely the in-memory transformation.

## 7. Next implementation milestone

The next milestone should add the review domain model before DOCX rewriting:

1. finding state: unreviewed / accepted / rejected / changed;
2. action: keep / pseudonymize / remove / redact;
3. merge/split entity identity;
4. immutable review decisions;
5. tests for conflicting and overlapping findings.

After that, DOCX support can reuse the same reviewed entity model rather than embedding policy decisions in the file-format adapter.
