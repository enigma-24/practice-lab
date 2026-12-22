# ADR 0005: Tenancy enforcement

- Status: accepted
- Date: 2026-12-01
- Deciders: author

## Context

Multi-tenant from day one. Every tenant-scoped table carries `tenant_id`. Isolation must be enforced in one place and proven by tests.

## Decision

Use EF Core global query filters keyed to a request-scoped tenant context for reads, plus centralised tenant validation on writes (a `SaveChanges` interceptor or override). Do not rely on application code remembering `WHERE tenant_id = ...` in every query.

- Tenant resolution: slug on public pages; membership on admin requests; the membership table is authoritative (ADR 0001).
- The tenant context is **fail-closed**: with no resolved tenant, queries return nothing or throw — never all rows.
- Foreign keys and unique indexes are tenant-consistent; for example, the double-booking uniqueness constraint includes `tenant_id`.
- Raw SQL and cross-tenant reporting bypass the filter by design; they require explicit review and tests.
- The outbox worker uses per-tenant scopes, not a global `IgnoreQueryFilters`.
- Cache keys and logs include the tenant.

## Consequences

- One enforcement point; new entities inherit the filter when registered.
- Writes are validated centrally, not per handler.
- Postgres row-level security remains a future option if raw SQL grows.
- Integration tests create two tenants and assert cross-tenant reads and writes fail.

## Alternatives considered

- Postgres row-level security: stronger defence in depth, but more setup and harder debugging with EF Core. Revisit if raw SQL grows.
- Schema per tenant: migration and connection handling multiply for little gain.
- Database per tenant: operational and cost weight the charter does not justify.
