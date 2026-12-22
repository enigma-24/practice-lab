# ADR 0010: Public repository and licence

- Status: accepted
- Date: 2026-12-22
- Deciders: author

## Context

PracticeLab is published as a single public repository. The project is a deliberate practice project whose outputs support code review and portfolio discussion, so publication is aligned with its purpose.

The content is suitable for publication: synthetic data only, no real client or health data, and no committed credentials. Publication also requires a licensing position and a security baseline appropriate to public code.

## Decision

- Publish a single public repository.
- Start from a curated initial snapshot rather than publishing earlier development history. The repository's durable record is its code, documentation and decision log.
- Grant no open-source licence: the default is all rights reserved. `LICENSE` and the README state that the code is a practice project, provided as-is with no warranty, that no reuse licence is granted, and that forks are not endorsed.
- Use a GitHub `noreply` identity for commits.
- Enable native secret scanning with push protection, branch protection/rulesets and optionally CodeQL.
- Do not add a separate gitleaks CI job; native scanning supersedes it. Keep the repository rule and revisit a narrowed custom-rule job only if a project-specific pattern is missed.

## Consequences

- The repository starts with one curated initial snapshot; earlier development history is not part of the public record.
- Publication is a one-way door: forks, clones and caches may retain content even if the repository is later made private.
- Deleting the repository later does not remove existing forks; they remain standalone and outside the owner's control.
- Forks remain possible through GitHub, but without a licence a fork has no reuse rights beyond GitHub's platform features. Some reviewers may be cautious about unlicensed code; the README notice makes the intent explicit.
- The standard warranty disclaimer that a permissive licence provides is absent; `LICENSE` supplies an as-is statement instead.
- The project must maintain public discipline: no personal details, real data or credentials in tracked files.
- Branch protection and native security tooling are available; CI becomes the real merge gate.
- `docs/context-map.md` records this decision.

## Alternatives considered

- MIT or Apache-2.0. Clear reuse grant and a standard warranty disclaimer, but both grant broad reuse rights the author does not want. Rejected.
- Publish the full development history. Preserves continuity, but earlier documents were not written for publication and old revisions may contain content that should not be public. Higher effort and risk. Rejected.
- Keep the repository private and add a gitleaks CI job. Keeps the code out of public view, but leaves branch protection, native scanning, CodeQL and GitLens+ unavailable and relies on custom CI. Rejected for this project.
- Maintain two repositories, one working and one public snapshot. Safest for unpublished notes, but two sources of truth and ongoing synchronization. Rejected by the author.
- Delete sensitive files from an existing repository and make it public. Does not address history or old revisions. Rejected.
