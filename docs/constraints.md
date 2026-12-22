# Constraints

## Cost

- Free tier only; target $0/month.
- A $5/month budget alert is set before the first deploy.
- No paid service, subscription or API plan without explicit approval.
- Stripe test mode only; no real charges.
- See `docs/cost.md`.

## Privacy and data

- Synthetic data only. No real personal, health, client or payment data.
- Design should be PHIPA/PIPEDA-aware: encryption at rest, audit logging, least privilege, retention. Document it; do not claim compliance.
- Secrets in environment variables or GitHub Secrets; never committed.

## Clean-room and IP

- Independent implementation: no vendor code, UI, assets, wording or branding.
- No scraping or reverse-engineering of a vendor's app.
- The product has its own name and design. If a specific vendor inspired the category, name the category, not the vendor.

## Public repository discipline

- This repository is public. Do not add personal information, local filesystem paths or credentials to tracked files, issues or pull requests.
- The project is a practice project; it is not employment and must never be presented as such.

## Scope

- v1 is defined in `docs/charter.md`; the out-of-scope list is binding.
- Any expansion needs a ticket and, if architectural, an ADR.
- No new tool is added without an ADR that records the gap it closes.
