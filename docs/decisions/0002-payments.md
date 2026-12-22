# ADR 0002: Payments topology

- Status: accepted
- Date: 2026-12-01
- Deciders: author

## Context

Clinics receive the money; the platform may take a fee. v1 must be simple enough to ship, but the real SaaS pattern is connected accounts.

## Decision

- **v1:** one platform Stripe account in test mode. Every payment carries `tenant_id` metadata and a local payment row keyed by `stripe_payment_intent_id`. The **local mapping is authoritative for tenant attribution**; metadata is a hint and audit trail.
- **v1.5:** move new payments to Stripe **Connect Accounts v2** (`POST /v2/core/accounts`), one connected account per clinic with a `merchant` configuration. **Destination-style charges** (`transfer_data` plus an application fee) are the default; fall back to Connect v1 only if a required capability is missing.
- Standalone additional Stripe accounts are rejected: they are created manually, have separate API keys and balances, and provide no application-fee or transfer primitives.
- v1 keeps the door open: Stripe calls behind a payment service; nullable `stripe_account_id` on payments; the account is a dimension in the ledger and reconciliation; no Connect onboarding or payout UI.
- Historical test payments are not migrated; only new payments move to Connect.
- v1 defaults (proposed; settle at ticket 5): CAD only; Stripe Payment Element; automatic capture; admin-triggered full and partial refunds; disputes out of scope; zero-deposit services skip Stripe.

## Open follow-up

No-show fee collection is not yet decided: **A** saved payment method plus off-session charge (recommended), **B** receivable only, or **C** defer to v1.5. Settle in ticket 5.

## Consequences

- v1 is simpler and ships sooner; it is not the final architecture.
- The platform is merchant of record in v1 and holds clinic funds; the ledger must distinguish the clinic's economic balance from platform fees.
- Migration to Connect is an additive v1.5 epic: roughly 20–30 h with the door-open design and destination charges, 30–40 h for direct charges, and 10–20 h more if v1 hardcodes single-account assumptions.
- New payments only; historical refunds stay on the platform account.
- No real money in either phase.

## Alternatives considered

- Connect from day one: more realistic, but adds onboarding, account links, KYC states and payout reconciliation before the core booking works.
- Direct charges instead of destination charges: more realistic for dispute ownership, but more webhook and account-scoped work.
- Standalone multiple Stripe accounts: rejected; not a platform model.
