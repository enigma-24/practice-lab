# Cold-start protocol

Run this at the start of a new session or when handing the repository to another agent. It is the reproducibility test for the context system.

## Read

1. `AGENTS.md` — non-negotiables, conventions, commands. Claude Code loads `CLAUDE.md`, which points here.
2. The files in its "Read first" list, in that order — including `docs/workflow.md` for process, mentoring mode and skill gates.
3. `docs/status.md` — current ticket, branch and blockers.
4. `docs/context-map.md` — settled and open decisions.
5. The current ticket in full, then the ADRs it names.

## Before writing code

A. Answer the cold-start questions in `docs/context-map.md` in your own words, briefly. State any that the docs leave missing or ambiguous.
B. List the open decisions from `docs/context-map.md` and say which, if any, block the current ticket.
C. Propose a plan for the current ticket: the session slice (goal, done when, out of scope, stop if — see `templates.md` — Session contract), files to create or change, acceptance checks, anything needed from the author, and the skill gates that apply (or why none do) plus any conflict with repo rules. Stop and wait for confirmation.

## Standing rules

- Free tier only: $0/month target, $5 budget alert before the first deploy, no paid service without explicit approval, Stripe test mode only.
- Synthetic data only. No real personal or health data.
- Clean-room: no vendor cloning, no copied UI/assets/branding, no scraping or reverse-engineering a vendor's app.
- v1 scope only. Expansion needs a ticket and, if architectural, an ADR.
- One ticket = one branch = one PR; CI gates merges and branch protection requires the checks. Tests are part of done.
- One session = one slice: take the current `Next action` from `docs/status.md`, agree the done criterion, and stop at the boundary. End with green build/tests, a commit, `docs/status.md` updated, and decisions recorded. Do not start an adjacent concern without explicit approval.
- Mentoring mode: default to alternate-per-task; explain the why before the how, one concept at a time; review together (`docs/workflow.md`).
- If the repository is not git-initialised or required tooling is missing, report it before doing anything.
- Record state in `docs/status.md` and decisions in an ADR. Do not duplicate facts across documents.
- Do not restate project context in a session prompt; see `docs/workflow.md` — Session prompts.
