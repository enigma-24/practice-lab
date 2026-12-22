# Cost

## Target: $0/month on the free path

| Item | Free path | Paid alternative | Notes |
|---|---|---|---|
| GitHub + Actions | $0 | — | Free for public repos; ~2,000 min/mo private |
| Container registry | $0 (GHCR) | Azure ACR ~$5/mo | GHCR is enough |
| API/worker hosting | $0 (Azure free tier, scale-to-zero) | $10–20/mo | Free tier has quotas |
| PostgreSQL | $0 (free managed tier or container) | Azure Flexible Server ~$12–15/mo | Main paid item if managed |
| AI service | $0 (Ollama local; free API tier) | $0–5/mo | Cache results; batch evals |
| Stripe | $0 | — | Test mode only |
| Email | $0 (free tier) | ~$0 | Real sending only for the demo |
| Observability | $0 (free tiers) | — | Logs, traces, uptime |
| Domain | $0 (platform URL) | $10–20/yr | Optional |
| SMS | $0 (mocked) | ~$1–2/mo + per message | Keep mocked |

## Scenarios

- **Free path:** $0/month; $0–20 one-time if a domain is added.
- **Managed path:** ~$15–20/month, ~$50–75 over a three-month build.

## Rules

- Set a $5/month budget alert before the first deploy.
- No paid service without explicit approval.
- Watch for always-on resources, managed databases, registries and token loops.
- Free-tier terms change; verify at provisioning time.

## Time

- v1: 40–80 hours.
- Full vision: 100–150 hours.
- At 5–8 hours/week: roughly 2–3 months for v1, 4–6 months for the full vision.
