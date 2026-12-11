# AGENTS.md

## Mission

Develop SASD Document Sanitizer as a local-first privacy gateway that produces verifiable, AI-safe working copies of documents.

## Non-negotiable safety rules

1. Original documents must never be overwritten.
2. Core processing must not require cloud services.
3. Do not write plaintext sensitive values to ordinary logs, telemetry, exception messages, or audit reports.
4. A transformation is not proof of sanitization. Verification must inspect the produced output independently.
5. Security status must be fail-closed: errors or incomplete parsing must never result in a green/safe status.
6. Reversible pseudonym mappings must be kept separate from sanitized output and must be protected before production use.
7. Deterministic detectors should be preferred where they provide adequate accuracy. Probabilistic detection must expose uncertainty.
8. Add tests for every detector and every leak-verification rule.
9. Keep document parsing, detection, transformation, and verification separated so that verification does not merely trust transformation state.
10. Do not claim legal compliance or complete anonymization solely from a successful software run.

## Current development scope

Phase 1 now includes a dependency-light .NET 8 core, CLI, DOCX package inspection, verified DOCX rewriting, comment removal and conservative simple tracked-change normalization.

High-confidence automatic detectors:
- e-mail addresses
- IBAN
- IPv4/IPv6 addresses
- HTTP/HTTPS URLs

A conservative phone-number detector exists for future reviewed workflows but is not enabled by default.

Next priorities:
1. DOCX metadata policy and author/last-editor sanitization
2. advanced tracked-change and hidden-text handling
3. Custom XML / external relationship policy
4. interactive review UI and reviewed phone-number workflow
5. local semantic NER and entity resolution
6. encrypted reversible mapping vault
7. PDF and OCR pipeline

## Coding principles

- Clean Architecture boundaries.
- Small immutable domain records where practical.
- Explicit interfaces at trust boundaries.
- No hidden network calls.
- Tests before enabling a detector by default.
- Important security decisions should always have inline rationale.
