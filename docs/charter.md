# Charter

## Problem

Multi-practitioner wellness clinics need to take bookings, enforce cancellation policies, collect deposits, send reminders and reconcile payments without buying and learning a full practice-management suite. The first job is scheduling and money; charting and clinical records are out of scope.

## Users

- **Clinic owner** — manages practitioners, services, availability and policies; sees bookings and payments.
- **Practitioner** — sees their schedule; may manage their own availability.
- **Front desk** — books, reschedules, cancels, refunds, marks no-shows.
- **Client** — books without an account, pays a deposit, receives confirmation and reminders.

## v1 scope

1. **Tenancy and identity** — tenants (clinics), users, memberships, roles (owner / practitioner / front desk); email/password auth; tenant resolution by slug; public booking page.
2. **Catalog and availability** — practitioners, services, weekly availability rules, time off; slot generation in the clinic's time zone.
3. **Booking** — concurrency-safe appointment creation; cancellation policy; reschedule.
4. **Payments** — Stripe test-mode deposit at booking; refunds; no-show fees; idempotent webhook handling; payment ledger.
5. **Admin calendar** — view, cancel, reschedule, refund, mark no-show.
6. **Reminders** — one email 24h before, with AI-drafted wording (AI feature 1).
7. **Platform** — Docker Compose locally; CI on every push; staging and production deploys; structured logs, traces, health checks and one alert.

## Out of scope for v1

- Clinical charting, SOAP notes, prescriptions.
- Insurance and direct billing.
- Telehealth.
- SMS (mocked only).
- Mobile apps.
- Multi-location clinics.
- Stripe Connect payouts (v1.5).
- Real payment methods or real money.
- Real client data.

## Multi-tenancy

Multi-tenant from day one. Every tenant-scoped table carries `tenant_id`. Tenant resolution is by slug on public pages and by the authenticated user's membership in the admin app. Isolation is enforced in one place (see ADR 0005) and proven by integration tests that attempt cross-tenant reads and writes.

## AI features

All three are planned; each ships and is evaluated before the next begins.

1. **Reminder / cancellation drafting** — one email per appointment; evaluated on tone, factual accuracy (time, practitioner, service, policy) and the absence of invented details.
2. **Payment-exception triage** — for a failed, duplicate or mismatched payment, suggest the likely cause and next action; evaluated against a labelled set.
3. **Weekly admin summary** — summarise bookings, cancellations, no-shows, revenue and exceptions; evaluated for factual accuracy against the underlying data.

One Python service, three endpoints, one shared eval harness.

## Definition of done (v1)

- All seven v1 items implemented and deployed.
- Required tests pass in CI: tenant isolation, double-booking, webhook idempotency, DST.
- AI feature 1 evaluated, with metrics recorded in the repo.
- Staging and production environments; deploy on merge.
- Logs, traces, health checks and one alert.
- ADRs for significant decisions; at least one incident drill written up.
- README explains what it is, how to run it and the trade-offs.

## Clean-room and privacy

- Independent implementation: no vendor code, UI, assets, wording or branding; no scraping or reverse-engineering of a vendor app.
- Synthetic data only. The design should be PHIPA/PIPEDA-aware (encryption at rest, audit logging, least privilege, retention), but no real personal health information is stored.
