# ADR 0004: AI service shape

- Status: accepted
- Date: 2026-12-01
- Deciders: author

## Context

Three AI features are planned. The learning goals include Python and LLM application engineering with evaluation. The service is also chosen deliberately for Python exposure; the product does not require Python.

## Decision

One Python/FastAPI service with three endpoints (reminder drafting, payment-exception triage, weekly summary), one shared hand-written eval harness, and a prompt/review log. Local development uses Ollama; the deployed demo uses a free API tier with a hard quota and caches results.

- The service is stateless: no database, no tenant access, no public exposure.
- The .NET API owns `ai_runs`, caching, tenancy, retries and fallback, and sends only the current tenant's data.
- AI never blocks booking, payments or auth; reminders fall back to a static template; timeouts are short.
- Model and provider are pinned per environment and recorded per run; no paid tier without explicit approval.
- Model output is untrusted: validate it, never execute it; no secrets or cross-tenant data in prompts.

## Consequences

- One service, one deployment, one eval workflow.
- Python appears honestly as a service, not a Python-heavy codebase.
- Features ship in sequence; each is evaluated before the next starts.
- Adds a container, an HTTP contract and failure modes; the eval harness is hand-written, not a new framework.
- The feature-1 rubric and pass threshold remain open.

## Alternatives considered

- All-.NET with Semantic Kernel: simpler runtime, but does not close the Python gap.
- One service per feature: three deployments for no benefit.
- Hosted LLM only: cost and dependency; local-first is cheaper and offline.
