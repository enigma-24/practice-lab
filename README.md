# PracticeLab

> A multi-tenant clinic scheduling and payments platform, built as a production-shaped practice project.

PracticeLab is an independent, clean-room implementation of a common product category: booking, deposits, cancellation policies, reminders and payment reconciliation for multi-practitioner wellness clinics (registered massage therapy, chiropractic, acupuncture).

It is **not** a startup, a commercial product, or a clone of any vendor. It is a deliberate engineering practice project, built to simulate a real product-engineering workday and to exercise a stack that is missing or thin on the author's portfolio: Python, Docker, CI/CD, Azure, PostgreSQL, queues, observability, integration testing, OIDC, multi-tenancy, Stripe and LLM application engineering with evaluation.

## Why it exists

The project's purpose and success criteria are recorded in `docs/project-brief.md`. Its goals are work-environment fidelity, stack coverage and portfolio artifacts. Daily use and commercial viability are explicitly not goals.

## Scope and architecture

v1 scope and the binding out-of-scope list are in `docs/charter.md`. Components and key mechanisms are in `docs/architecture.md`.

## Status

Current state, branch and next ticket are tracked in `docs/status.md`.

## Documentation

| File | Purpose |
|---|---|
| `AGENTS.md` | Canonical agent instructions: entry point, non-negotiables, workflow and commands |
| `CLAUDE.md` | Claude Code pointer to `AGENTS.md` |
| `docs/project-brief.md` | Why the project exists and success criteria |
| `docs/charter.md` | Users, v1 scope, out-of-scope, definition of done |
| `docs/architecture.md` | Components, data model, tenancy, scheduling, payments, AI, platform |
| `docs/decisions/` | Architecture decision records |
| `docs/backlog/v1-tickets.md` | Tickets 0b–5, including sub-tickets 2a–2d |
| `docs/backlog/roadmap.md` | v1 / v1.5 / v2 depth path |
| `docs/workflow.md` | How work is done: branches, PRs, CI, environments, incidents |
| `docs/templates.md` | Incident note and AI feature log templates |
| `docs/constraints.md` | Cost, privacy, clean-room and scope rules |
| `docs/cost.md` | Running costs and the free path |
| `docs/glossary.md` | Domain vocabulary |
| `docs/context-map.md` | Traceability: every decision and where it lives |
| `docs/status.md` | Current ticket, branch and blockers; rewritten each session |
| `docs/prompts/cold-start.md` | Cold-start protocol for a new agent session |

## Quickstart

Prerequisites: Docker Desktop with Compose v2. The .NET 10 SDK, Node 22 and Python 3.12+ are only needed to run the test suites outside containers.

1. Create the local environment file and set a local-only database password:

   ```bash
   cp infra/.env.example infra/.env
   # edit infra/.env and set POSTGRES_PASSWORD
   ```

   `infra/.env` is untracked and local-only; never commit it.

2. Start the stack:

   ```bash
   docker compose -f infra/compose.yaml up -d --build
   ```

| Service | URL |
|---|---|
| API liveness | http://localhost:8080/health |
| API readiness (includes Postgres) | http://localhost:8080/health/ready |
| AI service | http://localhost:8000/health |
| Web app | http://localhost:5173 |
| Postgres | `localhost:5432` (database and user `practicelab`; password from `infra/.env`) |

Stop the stack with `docker compose -f infra/compose.yaml down`; add `-v` to delete the local database volume.

The Postgres password is applied only when the database volume is first created. If you change `infra/.env` later, reset the volume with `down -v` before starting again.

### Running the API on the host

The Compose stack injects its own configuration. To run the API or EF Core commands outside containers, store the local connection string in .NET user secrets — loaded only in `Development` and stored outside the repository:

```bash
dotnet user-secrets set "ConnectionStrings:PracticeLab" "Host=localhost;Port=5432;Database=practicelab;Username=practicelab;Password=<same password as infra/.env>" --project api
```

User secrets are never committed. Production configuration comes from environment variables or GitHub Secrets. Apply migrations with `dotnet ef database update --project api`.

All data is synthetic. Nothing in this stack connects to a real clinic, client or payment provider.

## Disclaimer

PracticeLab is a practice and portfolio project, not a commercial product. It is not medical, clinical, legal or financial advice, and it is not intended for production use or for real personal or health data.

The software is provided "as is", without warranty of any kind, express or implied, including merchantability, fitness for a particular purpose and non-infringement. To the maximum extent permitted by applicable law, the author accepts no liability for any use, misuse or damages arising from the software.

No licence is granted for reuse, modification or distribution beyond GitHub's platform features. Forks are not affiliated with or endorsed by the author.

## License

Copyright (c) 2026 enigma-24. All rights reserved. See [`LICENSE`](LICENSE).
