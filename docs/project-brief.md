# Project brief

## What

PracticeLab is a multi-tenant clinic scheduling and payments platform for multi-practitioner wellness clinics — registered massage therapy, chiropractic, acupuncture. v1 covers booking, deposits, cancellation policies, reminders and payment reconciliation.

## Name

PracticeLab carries a double meaning: a clinic **practice** (the customer) and a **lab** for practising the craft. The name is honest about the project being a deliberate rehearsal rather than a startup.

## Why this project exists

PracticeLab is a deliberate practice project with three goals, in priority order:

1. **Work-environment fidelity.** Simulate a real product-engineering day: tickets, branches, PRs, CI gates, environments, deploys, logs, alerts, incidents and decisions.
2. **Stack coverage.** Exercise languages, tools and services that are missing or thin on a conventional .NET portfolio: Python, Docker, CI/CD, Azure, PostgreSQL, queues/outbox, observability, integration testing, OIDC, multi-tenancy, Stripe and LLM application engineering with evaluation.
3. **Portfolio artifacts.** Produce a repository and a set of stories — decisions, failures, trade-offs — that support code review and engineering conversations. The project is not a live-coding drill; its outputs are review material.

Daily use and commercial viability are explicitly **not** goals.

## What this project is not

- Not a startup, a commercial product or a revenue bet.
- Not a clone of any vendor. It is an independent, clean-room implementation of a common category.
- Not a consumer wellness app.
- Not a place for real personal health information. All data is synthetic.

## Success criteria

At the end of v1:

- The system is deployed and multi-tenant, with staging and production.
- Tests prove tenant isolation, double-booking prevention, webhook idempotency and DST-correct slots.
- AI feature 1 is evaluated against a labelled set with recorded metrics.
- CI gates every merge; logs, traces, health checks and one alert are in place.
- The repo contains ADRs, incident notes and a README that explains the architecture and trade-offs.
- The repository supports a detailed walkthrough of decisions, failures and what would change.
