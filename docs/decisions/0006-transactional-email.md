# ADR 0006: Transactional email

- Status: accepted
- Date: 2026-12-01
- Deciders: author

## Context

Email confirmation, password reset and password-change notification are in v1; reminders follow. Development must stay $0, offline and deterministic, with synthetic data only.

## Decision

- One `IEmailSender` abstraction; SMTP implementation via MailKit.
- Development and CI use **Mailpit** as a local SMTP sink (SMTP 1025, web inbox 8025, HTTP API) and a recording fake in tests.
- Auth emails are sent **inline after the database commit**; reminder emails go through the outbox (ADR 0003).
- A hosted provider is deferred to the first deploy: free tier, credentials in environment variables, no paid service without explicit approval.
- No email I/O inside a database transaction. Send failure never rolls back the state change; log it and allow a resend.
- SMTP timeouts; rate limits on reset/resend; generic reset responses regardless of account existence; tokens never logged.

## Consequences

- $0, offline, deterministic; no external dependency in development or CI.
- Mailpit is not production; provider differences (TLS, authentication, deliverability, quotas) surface at first deploy.
- One email path is reused by reminders.
- ADR 0007 is reserved for the .NET LTS version.

## Alternatives considered

- MailHog: effectively unmaintained.
- smtp4dev: viable, but a weaker Docker and API story.
- Hosted sandbox (Mailtrap/Mailosaur): external dependency, quotas, messages leave the machine.
- Postfix/Dovecot: overkill and open-relay risk.
- Log-only: no SMTP path, no clickable link, no transport exercise.
