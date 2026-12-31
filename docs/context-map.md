# Context map

This file maps every settled decision and constraint to its source of truth. If a decision is not listed here, it is open or belongs in an ADR.

## How context is stored

Agent context is git-tracked Markdown in three layers: an entry point (`AGENTS.md`, with `CLAUDE.md` as a pointer for Claude Code), the knowledge docs under `docs/`, and this file plus `docs/status.md` for the index and current state. One owner per fact; other documents link rather than copy. Start a session with `docs/prompts/cold-start.md`; current state comes from `docs/status.md`.

## Decisions and constraints

| # | Decision / constraint | Recorded in |
|---|---|---|
| 1 | Product: multi-tenant clinic scheduling + payments | `docs/project-brief.md`, `docs/charter.md` |
| 2 | Purpose: work simulation, stack coverage, portfolio artifacts; not daily use or commercial | `docs/project-brief.md` |
| 3 | Users: owner, practitioner, front desk, client | `docs/charter.md` |
| 4 | v1 scope (seven items) and out-of-scope list | `docs/charter.md` |
| 5 | Multi-tenant from day one; isolation tests | `docs/charter.md`, `docs/architecture.md`, ADR 0005 |
| 6 | Three AI features, sequenced; one service, one eval harness | `docs/charter.md`, `docs/architecture.md`, ADR 0004 |
| 7 | Stack: .NET API + worker, React/TS, Python/FastAPI, Postgres, Stripe test, Docker, Actions, Azure, OTel | `docs/architecture.md` |
| 8 | Identity: ASP.NET Core Identity + OpenIddict; PKCE; membership-authoritative roles; email lifecycle | ADR 0001, ADR 0006 |
| 9 | Payments: platform account v1; Connect Accounts v2 at v1.5; destination-style charges | ADR 0002 |
| 10 | Queue: outbox + `SKIP LOCKED` v1 | ADR 0003 |
| 11 | Clean-room; no vendor clone; synthetic data only | `docs/constraints.md`, `docs/charter.md` |
| 12 | Cost ceiling: free path, $5 alert, no paid services | `docs/constraints.md`, `docs/cost.md` |
| 13 | Workflow: ticket → branch → PR → CI; ADRs; weekly review; incident drills | `docs/workflow.md` |
| 14 | Tickets 0b–5 with acceptance criteria | `docs/backlog/v1-tickets.md` |
| 15 | Roadmap v1 / v1.5 / v2 | `docs/backlog/roadmap.md` |
| 16 | Public repository discipline: no personal details, local paths or credentials in tracked files | `docs/constraints.md`, `AGENTS.md` |
| 17 | Email transport: `IEmailSender` + local Mailpit; auth mail inline; provider deferred | ADR 0006 |
| 18 | Agent skill packs: manual, pinned, subordinate; one owner per gate | `docs/workflow.md` |
| 19 | Mentoring mode: alternate per work item; explain before implementing | `docs/workflow.md`, `AGENTS.md` |
| 20 | Ticket decomposition and branch prefixes | `docs/workflow.md` |
| 21 | Runtime: .NET 10 LTS for API and worker | ADR 0007 |
| 22 | Client portal deferred to v1.5; client records vs accounts; one identity store | ADR 0008 |
| 23 | Local dev secrets: .NET user secrets plus untracked `infra/.env`; no committed credentials | `README.md` |
| 24 | Branch updates: rebase local, merge published; force-with-lease only | `docs/workflow.md` |
| 25 | EF Core schema conventions: quoted PascalCase identifiers; Identity user store without role tables; membership roles authoritative | `docs/architecture.md`, ADR 0001 |
| 26 | Tenant-context population: scoped read/write split; endpoint filter per tenant route group; `MapTenantGroup` + marker + startup guard | ADR 0009 |
| 27 | Session usage: one work item per session; session contract; handoff via status; clear vs compact rules | `docs/workflow.md`, `docs/references/context-engineering.md` |
| 28 | Repository: single public repository, no open-source licence (all rights reserved); native secret scanning and branch protection | ADR 0010 |

## Open decisions

- No-show fee collection mechanism — ADR 0002 follow-up; settle at ticket 5 (option A recommended).
- Azure hosting service (Container Apps vs App Service) — decide at first deploy.
- AI feature 1 rubric and pass threshold.
- Whether to add Bicep/Terraform for infrastructure as code.
- Delegated implementation defaults — ADR 0002 (v1 payment defaults); settle at ticket 5. Identity defaults are recorded in ADR 0001; the session enforcement design and implementation remain pending. Ticket 1 defaults are settled in the backlog.

## Cold-start checklist

A new agent with only this folder should be able to answer:

1. What is this project and why does it exist? → `docs/project-brief.md`
2. What is in v1 and what is out? → `docs/charter.md`
3. What is the definition of done? → `docs/charter.md`
4. What is the stack and why? → `docs/architecture.md`
5. How is multi-tenancy enforced and tested? → `docs/architecture.md`, ADR 0005; tenant-context population in ADR 0009
6. How are bookings made concurrency-safe? → `docs/architecture.md`, ticket 4
7. How are payments handled? → `docs/architecture.md`, ADR 0002, ticket 5
8. What are the AI features and how are they evaluated? → `docs/charter.md`, ADR 0004
9. What is the workflow? → `docs/workflow.md`
10. What are the constraints? → `docs/constraints.md`, `docs/cost.md`
11. What is open? → this file
12. What is the first ticket? → `docs/backlog/v1-tickets.md` starts at ticket 0b; the current or next ticket is in `docs/status.md`
13. What must never be done? → `docs/constraints.md`, `AGENTS.md`

Run this list as a drill using `docs/prompts/cold-start.md`; current state comes from `docs/status.md`.

## Provenance

These documents were settled in a planning session on 2026-11-30 and reviewed on 2026-12-01. They are the source of truth; the project does not depend on any other repository or conversation.
