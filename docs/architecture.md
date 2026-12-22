# Architecture

## Components

| Component | Technology | Responsibility |
|---|---|---|
| Web app | React + TypeScript (Vite) | Public booking page; admin calendar |
| API | .NET (current LTS) | Auth, tenants, catalog, availability, bookings, payments |
| Worker | .NET | Outbox processing, reminders, payment retries, nightly reconciliation |
| AI service | Python 3.12+, FastAPI | Three AI endpoints and the eval harness |
| Database | PostgreSQL | All state; tenant-scoped tables; outbox |
| Payments | Stripe test mode | Deposits, refunds, webhooks |
| Queue | Postgres outbox with `FOR UPDATE SKIP LOCKED` (v1) | Reliable asynchronous work |
| Local environment | Docker Compose | Postgres, API, worker, AI, web |
| CI/CD | GitHub Actions | Build, tests, integration tests, images, deploy |
| Hosting | Azure free tier (Container Apps or App Service) | API, worker, AI, web |
| Observability | OpenTelemetry, structured logs, health checks, one alert | Traces, errors, uptime |

## Booking flow

1. Client opens the public booking page for a tenant slug.
2. API returns practitioners, services and available slots, computed from availability rules, time off, existing appointments and the clinic time zone.
3. Client selects a slot and submits details.
4. API creates the appointment in a transaction, protected by a uniqueness constraint against double-booking, and creates a Stripe PaymentIntent for the deposit.
5. Client pays; Stripe sends a webhook.
6. API verifies the signature, stores the event idempotently by event ID, and posts ledger entries.
7. The worker sends a confirmation email and schedules a reminder 24h before.
8. Nightly, the worker reconciles the ledger against Stripe balance transactions and records exceptions.

## Data model (sketch)

This is a working sketch, not the migrated schema; migrations from ticket 2a are authoritative.

Implemented in ticket 2a: EF Core defaults are used for identifiers, so tables and columns are quoted PascalCase (`Tenants`, `Memberships`, `AspNetUsers`). Identity uses `IdentityUserContext<AppUser, Guid>` — users, claims, logins and tokens, but **no Identity role tables**, because membership roles are authoritative (ADR 0001). `Memberships` has a composite key `(TenantId, UserId)`, cascade foreign keys and a `CK_Memberships_Role` check constraint. The initial migration is applied; it is immutable and further schema changes are new migrations.

- `tenants` — id, slug, name, timezone, currency, created_at
- `users` — id, email, password_hash, created_at
- `memberships` — tenant_id, user_id, role; unique (tenant_id, user_id)
- `practitioners` — id, tenant_id, display_name, active
- `services` — id, tenant_id, name, duration_min, price_cents, deposit_cents, buffer_min
- `availability_rules` — id, tenant_id, practitioner_id, weekday, start_local, end_local
- `time_off` — id, tenant_id, practitioner_id, starts_at_utc, ends_at_utc
- `clients` — id, tenant_id, name, email, phone
- `appointments` — id, tenant_id, practitioner_id, service_id, client_id, starts_at_utc, ends_at_utc, status, cancellation_policy_snapshot
- `payments` — id, tenant_id, appointment_id, stripe_payment_intent_id, amount_cents, currency, status
- `refunds` — id, tenant_id, payment_id, stripe_refund_id, amount_cents, reason, status
- `ledger_entries` — id, tenant_id, payment_id, account, debit_cents, credit_cents, created_at (debits equal credits per transaction)
- `webhook_events` — id, stripe_event_id unique, type, payload, received_at, processed_at
- `outbox` — id, tenant_id, type, payload, created_at, processed_at, attempts
- `ai_runs` — id, tenant_id, feature, input_hash, output, model, latency_ms, created_at
- `eval_cases` — id, feature, input, expected, notes

All tenant-scoped tables carry `tenant_id` with an index; foreign keys must be tenant-consistent.

## Key mechanisms

### Tenancy

- Resolution: slug on public pages; membership check on admin requests.
- Enforcement: one place only, per ADR 0005 (default: EF Core global query filter; alternative: Postgres row-level security).
- Writes validate the tenant on the entity.
- Tests: two tenants; assert cross-tenant reads and writes fail.

### Scheduling

- Store timestamps in UTC; availability rules are local wall-clock times in the clinic time zone.
- Slot generation converts local rules to UTC per date and handles DST transitions (nonexistent and duplicated local times).
- Apply service duration and buffer per service.
- Booking uses a transaction plus a uniqueness constraint on active (practitioner, start) pairs; concurrent requests yield exactly one success.

### Payments

- Stripe test mode only; card data never touches the app.
- Webhooks: verify signature; store event ID uniquely; process idempotently; retries safe.
- Ledger: double-entry postings for deposit, fee, refund and no-show fee; debits equal credits.
- Reconciliation: nightly comparison with Stripe balance transactions; exceptions recorded.
- v1: one platform Stripe account with `tenant_id` metadata. v1.5: Stripe Connect (ADR 0002).

### AI service

- One FastAPI service, three endpoints, one shared eval harness.
- Local development uses Ollama; the deployed demo uses a free API tier with a hard quota; results are cached in `ai_runs`.
- Each feature has a labelled eval set and a recorded metric.
- Maintain a prompt/review log per feature (`docs/ai/`).

### Platform

- Docker Compose for local parity.
- GitHub Actions: build, unit tests, integration tests (Testcontainers), image build/push, deploy on merge.
- Staging and production; promotion is deliberate.
- OpenTelemetry traces across API → outbox → worker → AI; structured logs with correlation IDs; `/health`; one alert on reconciliation failure or 5xx rate.
- $5/month budget alert; free tiers only.

## Testing strategy

- **Unit** — domain logic: slot generation, policy evaluation, ledger balancing.
- **Integration** — API + Postgres with Testcontainers; tenant isolation; concurrency; webhook idempotency.
- **Contract** — API ↔ AI service request/response shapes.
- **AI evaluation** — labelled eval cases per feature, metrics recorded in `docs/ai/`.
- **UI** — vitest for components; one end-to-end booking flow when the UI stabilises.

## Failure modes to rehearse

- Duplicate webhook delivery.
- Out-of-order webhook delivery.
- Worker killed mid-reconciliation.
- Two concurrent bookings for the same slot.
- Deposit succeeds after a cancellation.
- DST boundary scheduling.
- Cross-tenant access attempt.
