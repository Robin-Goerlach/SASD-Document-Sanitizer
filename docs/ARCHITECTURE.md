# SASD Document Sanitizer – Architecture

**Status:** Phase 1 / early DOCX pipeline  
**Target runtime:** .NET 8  
**Principle:** local-first, fail-closed, verify-after-transform

## 1. Trust boundaries

The application deliberately separates five responsibilities:

1. **Extraction / inspection** – obtain content and structural risk information from an input format.
2. **Detection** – identify candidate sensitive entities.
3. **Review / policy** – decide what should happen to each candidate.
4. **Transformation** – create a new working copy.
5. **Verification** – inspect the produced artifact independently.

The verifier must never treat a successful transformation call as proof that an output is safe.

## 2. Core pipeline

```text
Input content
   ↓
DetectionPipeline
   ├── EmailDetector
   ├── IbanDetector + MOD-97
   ├── IpAddressDetector
   └── UrlDetector
   ↓
ReviewSession
   ├── UNREVIEWED / ACCEPTED / REJECTED / CHANGED
   ├── KEEP / PSEUDONYMIZE / REMOVE / REDACT
   ├── overlap conflicts
   └── entity merge / split
   ↓
PseudonymMap
   ↓
Transformation
   ↓
Verification
```

A conservative `PhoneNumberDetector` exists but is intentionally not enabled in the automatic high-confidence pipeline until an interactive review workflow is available.

## 3. Overlap handling

Detection does not silently discard overlaps.

For example:

```text
https://192.168.20.254/private
        └──────────┘ IP candidate
└──────────────────────────────┘ URL candidate
```

Both candidates reach the review layer. The current automatic high-confidence policy prefers the larger containing span and rejects the nested candidate. Later UI-based review can expose the conflict explicitly.

## 4. DOCX inspection model

DOCX/DOCM files are treated as ZIP/OOXML packages, not as plain text files.

The inspector inventories package parts such as:

- `word/document.xml`;
- headers and footers;
- comments;
- footnotes and endnotes;
- core, extended and custom properties;
- Custom XML;
- relationship files;
- embedded objects;
- media;
- VBA projects;
- digital signatures.

The inspector also detects structural risk features:

- residual comment structures not handled by the active policy;
- unsupported or residual tracked-change structures;
- hidden-text formatting;
- external relationships;
- Custom XML;
- embedded objects;
- macros;
- digital signatures.

Inspection is bounded by entry-count, XML-size and total-uncompressed-size limits. Exceeding a limit is an incomplete inspection and therefore cannot produce a green result.

## 5. Logical Word text reconstruction

Word often splits one visible value across several runs:

```xml
<w:r><w:t>peter@</w:t></w:r>
<w:r><w:t>example.org</w:t></w:r>
```

Detection must still see:

```text
peter@example.org
```

The inspector therefore reconstructs paragraph text from actual Word text carriers such as `w:t`, `w:delText` and `w:instrText`, while ignoring formatting whitespace introduced by XML indentation.

## 6. DOCX transformation model

The first DOCX writer is intentionally asymmetric:

- it rewrites only sensitive findings that are completely contained in one XML text node;
- it does not guess how to rewrite a finding spanning multiple runs;
- it uses one shared `PseudonymMap` across transformed package parts;
- non-transformable package parts are copied;
- the source package is never overwritten.

This asymmetry is a security feature rather than a limitation hidden from the user.

A split-run sensitive value that could not be rewritten must remain detectable by the post-export analyzer and therefore prevent `PASS`.

The DOCX layer also performs explicit structural transformations:

- removes comment-related package parts;
- removes Word comment range/reference markers;
- removes comment relationships and content-type overrides;
- accepts simple inserted/moved-to revisions by unwrapping them;
- removes simple deleted/moved-from revisions;
- records structural actions separately from text replacements.

Complex revision forms remain detectable as `TrackedChanges` and therefore cannot silently become `PASS`.

## 7. Post-export verification

The produced DOCX is closed, re-opened and inspected as a new artifact.

Two verification paths run:

### 7.1 Detector-based residual scan

The full DOCX analyzer runs again over the exported package.

Any remaining high-confidence sensitive finding causes `FAIL`.

### 7.2 Exact-original leak scan

The verifier also searches the exported artifact for the exact values that were actually replaced.

This provides a second check that does not depend solely on running the same detector rules twice.

IBAN verification additionally checks compact normalized form so whitespace changes cannot hide a residual value.

## 8. PASS / WARN / FAIL

### PASS

The output package:

- can be re-opened and inspected completely;
- contains no remaining high-confidence detector findings;
- contains none of the replaced original values;
- contains none of the currently unsupported high-risk DOCX features.

### WARN

No sensitive finding or replaced original value remains, but the document still contains review-required features such as:

- comments;
- tracked changes;
- hidden-text formatting;
- Custom XML;
- external relationships;
- embedded objects;
- macros;
- digital signatures.

The development CLI treats WARN as fail-closed and does not release the temporary DOCX.

### FAIL

Examples:

- input or output inspection is incomplete;
- a split-run e-mail remains after transformation;
- any high-confidence sensitive finding remains;
- any replaced original value is found again;
- package transformation fails.

## 9. CLI release boundary

`sanitize-docx` writes to a unique temporary file first.

Only a `PASS` result is moved to the requested final path.

`WARN` and `FAIL` outputs are discarded; the PII-minimized audit report remains.

This guarantees that a partially processed file cannot accidentally acquire the approved `.sanitized.docx` filename.

## 10. Current project boundaries

```text
Sasd.DocumentSanitizer.Core
    domain records
    deterministic detectors
    review state and policy
    entity identity
    pseudonymization
    text transformation
    exact-value leak verification

Sasd.DocumentSanitizer.Documents.Docx
    OOXML package inspection
    logical text reconstruction
    risk feature inventory
    per-node transformation
    exported-artifact analysis
    PASS / WARN / FAIL decision

Sasd.DocumentSanitizer.Cli
    sanitize-text
    inspect-docx
    sanitize-docx

Sasd.DocumentSanitizer.Documents.Pdf      (planned)
    extraction
    rendering/OCR adapters
    PDF hidden-content inventory

Sasd.DocumentSanitizer.App                (planned)
    review UI
    profiles
    entity merge/split interaction
    user decisions
```

## 11. Security invariants

- Never overwrite the source.
- Never mark an output safe after an exception or partial parse.
- Do not persist plaintext sensitive values in ordinary logs or audit reports.
- Keep reversible mappings separate from sanitized output.
- Prefer deterministic validation where possible.
- Any external/AI integration must remain optional and outside the core trust boundary.
- A `PASS` must describe the **actual exported artifact**, not an in-memory intent.
- Unsupported document structures must produce WARN/FAIL rather than optimistic success.

## 12. Next milestones

1. metadata policy and author/last-editor sanitization;
2. advanced tracked-change forms and hidden-text policy;
3. Custom XML and external-relationship policy;
4. stronger attribute-level detection/transformation;
5. interactive review UI;
6. local person/address NER and entity resolution;
7. encrypted reversible mapping vault;
8. PDF pipeline and OCR.
