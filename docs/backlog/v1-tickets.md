# v1 tickets

Work top to bottom. Each ticket is a branch and a PR. Acceptance criteria are the definition of done.

## Ticket 0 — Agent context mechanism (merged)

**Goal:** establish git-tracked Markdown context and the cold-start protocol.

- `CLAUDE.md` entry point.
- Knowledge docs under `docs/`, plus `docs/context-map.md` and `docs/status.md`.
- `docs/prompts/cold-start.md` read order, questions and plan-and-wait rule.

**Done when:** a fresh session can answer the cold-start questions and name the current ticket. Merged.

## Ticket 0b — Documentation hygiene and decision records

**Goal:** make the recorded decisions and process match the work, and remove duplicated docs without deleting files.

- Record ADRs 0001–0006 as accepted.
- Split ticket 2 into 2a–2d.
- Add mentoring mode, skill gates, precedence, ticket decomposition and branch prefixes to `docs/workflow.md`.
- Trim README duplication; consolidate incident/AI templates; mark the architecture data model as a sketch.
- Update `context-map.md`, `CLAUDE.md`, `docs/prompts/cold-start.md`, `docs/status.md`.

**Done when:** the cold-start drill finds every decision and the process; no file is deleted.

## Ticket 1 — Skeleton, Compose, CI

**Goal:** a runnable skeleton with the full local topology.

- Solution/project layout: `api`, `worker`, `ai`, `web`, `infra` (compose).
- Docker Compose: Postgres, API, worker, AI service, web.
- Health endpoints for API and AI.
- GitHub Actions: build + unit tests on push/PR.
- README quickstart.

**Implementation defaults (confirmed 2026-12-02):**

- Ports: API 8080, AI 8000, web 5173, Postgres 5432.
- .NET 10 LTS (ADR 0007); Python 3.12-slim; Node 22.
- Compose at `infra/compose.yaml`; Postgres 17; API `/health` (liveness) and `/health/ready` (DB check); AI `/health`.
- CI: `dotnet build/test`, `pytest`, `npm ci` + build + test, Compose config validation; no image push or deploy.
- Tests: minimal health checks only — API `/health` xUnit in `tests/PracticeLab.Api.Tests`, AI `/health` pytest, web render vitest; no integration tests in ticket 1.
- Web runs the Vite dev server in Compose; no bind mounts.
- Excluded: EF/migrations, Azure, image publishing, deploy, and the budget alert (due before the first deploy).

**Done when:** `docker compose up` starts everything; `GET /health` returns 200 for API and AI; CI is green on a PR.

## Ticket 2 — Tenancy, identity and account lifecycle (split into 2a–2d)

**Parent goal:** multi-tenant from day one; a user logs in and sees only their tenant.

Order: **2a → 2b → 2c → 2d**. Each sub-ticket is its own branch and PR; the parent closes when all merge.

### Ticket 2a — Tenancy foundation

**Goal:** tenant-scoped data that cannot leak across tenants.

- `tenants`, `users`, `memberships`; roles owner/practitioner/front desk.
- EF Core setup and first migration; tenant resolution by slug.
- Global query filter for reads; centralised `SaveChanges` validation for writes; fail-closed tenant context.
- Tenant-consistent foreign keys and unique indexes.
- Integration tests with tenants A and B: cross-tenant reads and writes fail.

**Done when:** isolation and endpoint-filter tests pass in CI; the startup guard test passes.

#### Slice 3b — Tenant-context population (next)

**Goal:** populate the scoped tenant context on public HTTP requests and guard tenant route groups.

- `MapTenantGroup` creates a tenant route group, attaches the slug-resolution endpoint filter and marker metadata.
- The filter reads the `slug` route value, resolves it with `TenantResolver`, sets `ITenantContextSetter`, and returns 404 when no tenant exists.
- The startup guard enumerates `IEndpointRouteBuilder.DataSources` and fails fast when a route under a tenant prefix lacks the marker.
- Register `ITenantContextSetter` as a forwarder to the scoped `TenantContext`; register `TenantResolver` scoped.
- Tests: a valid slug resolves and sets the context; an unknown slug returns 404; a missing or empty slug returns 404; the startup guard catches an unmarked tenant route; the full API suite stays green.

**Design:** ADR 0009.

**Out of scope:** the admin membership-resolution filter (2b), product-facing tenant endpoints (tests use a minimal test route), schema changes and deployment.

**Done when:** endpoint-filter and startup-guard tests pass in CI, and `dotnet ef migrations has-pending-model-changes` remains clean.

### Ticket 2b — Authentication

**Goal:** staff login through OIDC and a tenant-scoped view.

- Identity + OpenIddict in the API; Razor Pages for login/logout.
- Code + PKCE for the admin SPA; tokens in memory; refresh rotation.
- Minimal React client: callback, `/api/me`, tenant display, logout.
- OIDC staff-only; the public booking page stays anonymous.

**Done when:** a seeded user logs in via the browser and sees only their tenant.

Depends on 2a.

### Ticket 2c — Email transport

**Goal:** a provider-agnostic email path with a local sink.

- `IEmailSender` abstraction; MailKit SMTP sender; Mailpit in Compose (1025/8025); recording fake in tests.
- ADR 0006.

**Done when:** an integration test sends through SMTP and reads the message back.

### Ticket 2d — Account lifecycle

**Goal:** confirmation, reset and notification flows.

- Email confirmation; password reset; password-changed notification; resend; rate limits; non-enumerating responses.
- Razor Pages for confirm/forgot/reset.
- Tests: unconfirmed login rejected; link works once; expired/reused token rejected; reset changes the password; enumeration and rate-limit tests.

**Done when:** the full flow works end to end through Mailpit.

Depends on 2b and 2c.

## Ticket 3 — Catalog and availability

**Goal:** practitioners, services, availability, and correct slots.

- CRUD for practitioners, services, availability rules, time off.
- Slot generation API: service duration, buffer, clinic time zone, DST.
- Tests including a DST boundary in America/New_York.

**Done when:** slot output is correct across the DST transition; all tests pass.

## Ticket 4 — Booking and concurrency

**Goal:** a booking that cannot be double-booked.

- Booking endpoint in a transaction; uniqueness on (practitioner, start) for active appointments.
- Cancellation policy captured as a snapshot on the appointment.
- Test: two concurrent requests for the same slot produce exactly one 201 and one 409.

**Done when:** the concurrency test is deterministic in CI.

## Ticket 5 — Payments v1

**Goal:** deposits, webhooks, ledger, reconciliation.

- Stripe test-mode PaymentIntent for the deposit.
- Webhook endpoint: signature verification, unique event ID, idempotent processing.
- Ledger postings for deposit, fee, refund; debits equal credits.
- Nightly reconciliation against Stripe balance transactions; exception records.
- Tests: duplicate webhook does not double-post; refund updates the ledger; reconciliation matches.

**Done when:** all payment tests pass; the reconciliation report is visible.

## After ticket 5 (still v1)

- Admin calendar UI.
- Reminder worker + AI feature 1 with eval metrics.
- Deploy to staging and production; observability and one alert.
- First incident drill write-up.

## Proposed tickets (not scheduled)

### Secret scanning in CI (cancelled)

**Status:** cancelled 2026-12-22; superseded by ADR 0010.

**Why it was proposed:** a dummy credential in a test connection string was caught during the 2a review. It was removed, but only review caught it. The repo rule is "secrets via environment variables or GitHub Secrets; never committed"; a scanner would enforce that mechanically instead of relying on attention.

**Superseded by:** a public repository, where GitHub's native secret scanning and push protection are available on the free tier. The gitleaks job is cancelled rather than duplicated. Keep the repo rule; reopen a narrowed custom-rule ticket only if native scanning proves insufficient for project-specific patterns.

**Out of scope:** pre-commit hooks, secret rotation tooling, repository visibility changes.
