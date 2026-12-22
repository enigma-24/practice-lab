# ADR 0008: Client accounts and the client portal

- Status: accepted
- Date: 2026-12-08
- Deciders: author

## Context

Ticket 2a models identity and exposed a gap in the architecture: the documents do not distinguish a **client record** (a tenant-scoped person with contact details and booking history) from a **client account** (credentials, login and a portal). The charter says clients book without an account, and ADR 0001 says clients never get accounts, but neither explains the distinction or why the line was drawn there.

Real-world clinic software varies: some clinics run guest booking only, some offer client portals with one login across clinics, and some issue separate credentials per clinic. The last is a materially different identity architecture. This project's constraints are the binding v1 scope and the stack-coverage goals (auth/OIDC, React/TS, security, PHI awareness).

## Decision

1. **v1 keeps guest booking.** The v1 scope is unchanged; no client accounts are built in v1.
2. **The client portal is a v1.5 milestone**, after v1 is deployed.
3. **If built, it uses one Identity store.** A client account is an `AppUser` linked to per-clinic client records. "Separate per clinic" means data isolation by `tenant_id`, not per-clinic credentials.
   - **Recommended schema:** a separate client-to-record link table (for example `client_links (tenant_id, client_id, user_id)`). `Membership` and `MembershipRole` remain staff-only.
   - **Rejected alternative:** adding a `Client` value to `MembershipRole`. The `(tenant_id, user_id)` membership key cannot represent a staff member who also books as a client at the same clinic; staff queries and role checks would silently include clients; and mixing client access into a staff-role enum changes what `Membership` means without renaming it.
   - The v1.5 ticket confirms the table, its constraints and the corresponding authorization tests.
4. **The first slice is login plus "view my upcoming appointments" only.** Magic-link access is evaluated before password accounts; password accounts follow only if the learning warrants the extra lifecycle.
5. **Authorization and isolation tests for client data (IDOR) are required** before any portal feature ships.
6. **This supersedes ADR 0001's "clients never get accounts" clause from v1.5 onward.** v1 behaviour is unchanged.

## Consequences

- v1 success criteria are unaffected; the portal does not delay booking, payments, deployment or the required isolation tests.
- Multi-audience authentication and consumer-facing React/TS become explicit v1.5 learning goals.
- One identity store keeps operations simple; per-clinic credential separation is rejected.
- `MembershipRole` remains a staff-only enum; client access is modelled separately.
- A person who books at two clinics has two client records and, later, one login linked to both.
- The glossary, roadmap and context map record the distinction so future sessions do not re-litigate it.

## Alternatives considered

- **Guest-only forever** — simplest and cheapest, but leaves the realism gap and skips multi-audience auth learning.
- **Separate credentials per clinic** — stronger perceived separation, but multiplies identity operations (reset, lockout, support) and contradicts the one-store decision, for little additional learning.
- **Client accounts in v1** — most realistic soonest, but delays the core v1 artifacts and adds PHI/security surface before booking and payments are proven.
