# AGENTS.md

Guidance for AI coding agents working in this repository.

This is the canonical entry point for agent instructions. Claude Code loads `CLAUDE.md`, which is a pointer to this file.

## What this is

PracticeLab — a multi-tenant clinic scheduling and payments platform for multi-practitioner wellness clinics. It is a **deliberate practice project**, not a commercial product, and not a clone of any vendor. The project simulates a real product-engineering workday and exercises stack gaps.

## Read first

Before answering anything about scope, design or next steps, read:

1. `docs/project-brief.md` — why the project exists and what success means.
2. `docs/charter.md` — users, v1 scope, out-of-scope, definition of done.
3. `docs/architecture.md` — components and key mechanisms.
4. `docs/backlog/v1-tickets.md` — what to work on next.
5. `docs/constraints.md` — the hard rules.
6. `docs/status.md` — current ticket, branch and blockers; rewritten each session.
7. `docs/workflow.md` — process, mentoring mode, skill gates, ticket decomposition and branch prefixes.

For decisions, read `docs/decisions/`. For vocabulary, `docs/glossary.md`. For the index of settled and open decisions, `docs/context-map.md`.

## Non-negotiables

1. **Clean-room.** No vendor cloning, no copied UI/assets/wording/branding, no scraping or reverse-engineering of a vendor's app. Own design, own name.
2. **Synthetic data only.** No real personal or health data. Design should be PHIPA/PIPEDA-aware; do not claim compliance.
3. **Free tier only.** $0/month target; $5/month budget alert; no paid service without explicit approval; Stripe test mode only.
4. **Scope discipline.** v1 only. The out-of-scope list in the charter is binding. Any expansion needs a ticket and, if architectural, an ADR.
5. **Public repository discipline.** This repository is public. No personal details, real personal or health data, local paths or credentials in tracked files, issues or pull requests.

## Workflow

One ticket = one branch = one PR; CI is the merge gate and branch protection requires the checks to pass. ADR for significant decisions. Weekly review. Incident drills. Details in `docs/workflow.md`.

Context is git-tracked Markdown: this file is the entry point, `docs/` holds the knowledge, `docs/status.md` holds current state. One owner per fact; other documents link rather than copy. Update `docs/status.md` at the end of every session.

## Mentoring mode

The author is practising, not only shipping. Default to mentoring, not autopilot.

- At the start of each work item, agree who drives: the agent takes plumbing and boilerplate, the author takes core logic; either side can take a whole slice on request.
- Explain the why before the how; one concept at a time; brief before building.
- When the author asks the agent to implement, do it with a short design note and a walkthrough; the author reviews before commit.
- Review together: the author explains the change back; the agent flags what a senior reviewer would.
- One decision at a time; recommendation first; if the author says "too much", cut to one point.

Details in `docs/workflow.md`.

## Commands

Run from the repository root unless noted.

- Local stack: `docker compose -f infra/compose.yaml up -d` (requires `infra/.env`; see README); stop with `down` (keeps the database volume), `down -v` wipes it.
- API: `dotnet build PracticeLab.sln`, `dotnet test PracticeLab.sln`; EF: `dotnet ef migrations add <Name> --project api`, `dotnet ef database update --project api`.
- Web: `cd web && npm test` (also `npm run dev`, `npm run build`, `npm run lint`).
- AI: `cd ai && .venv/bin/pytest`.

## Conventions

- .NET LTS, C#, nullable enabled, async all the way.
- PostgreSQL; EF Core migrations.
- Python 3.12+; FastAPI; pydantic; pytest.
- React + TypeScript (Vite).
- Tests: xUnit, integration tests with Testcontainers, pytest, vitest.
- Commits: imperative and scoped; PRs state what, why, how tested.
- Secrets via environment variables or GitHub Secrets; never committed.

## NuGet package changes

- The agent identifies any NuGet packages needed for a task and reports each package ID, proposed version, and purpose to the author.
- The author adds NuGet package references. The agent must not add, remove, or change package references and must not run `dotnet add package` or another package-manager command that edits project dependency declarations.
- After the author adds the references, the agent may restore, build, test, and audit the dependencies as needed.

## Session start

Read the files in "Read first" and the current ticket. For any non-trivial task, run the cold-start protocol in `docs/prompts/cold-start.md` before writing code. Do not re-litigate settled decisions without a new ADR that supersedes the old one.

One session = one slice. Agree the goal, done criterion and out-of-scope work before coding; end with a commit, `docs/status.md` updated, and decisions recorded. See `docs/workflow.md` — Session slices and context hygiene.
