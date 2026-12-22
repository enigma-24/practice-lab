# ADR 0003: Queue and outbox

- Status: accepted
- Date: 2026-12-01
- Deciders: author

## Context

Webhooks, reminders and reconciliation need reliable asynchronous work without losing events.

## Decision

Use a Postgres outbox table plus a worker that claims rows with `FOR UPDATE SKIP LOCKED` in v1. Keep the outbox abstraction thin so the transport can change.

- The business change and the outbox row are written in the same transaction.
- The worker claims a batch in a short transaction with a lease (`locked_until`), processes outside the transaction, then marks the row processed or retries it.
- Rows carry `available_at` for delayed work (for example a 24-hour reminder), `attempts`, `last_error`, backoff, and a dead-letter/exception state after a maximum number of attempts.
- Index on `(processed_at, available_at)`; handlers are idempotent because delivery is at-least-once.
- Through the outbox: reminders, payment retries, and webhook side effects. Auth emails stay inline (ADR 0006). Nightly reconciliation is a scheduled worker job, not an outbox event.

## Consequences

- No extra infrastructure; transactional consistency; no lost enqueues.
- At-least-once delivery requires idempotent handlers and duplicate tolerance.
- Polling latency and database load are acceptable at this scale.
- Stuck rows are recovered by the lease; poison rows surface as exceptions with an alert.
- v2 can move to Azure Storage Queue or Service Bus behind the same abstraction.

## Alternatives considered

- Azure Storage Queue or Service Bus from day one: more "real", but extra moving parts and visibility-timeout semantics.
- RabbitMQ: unnecessary operational weight for a single worker.
- Hangfire/Quartz: a library hides the outbox pattern the project is meant to exercise.
- Postgres `LISTEN/NOTIFY`: a latency optimisation, not a replacement.
