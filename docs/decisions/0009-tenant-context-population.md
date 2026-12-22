# ADR 0009: Tenant context population

- Status: accepted
- Date: 2026-12-14
- Deciders: author

## Context

ADR 0005 chose EF Core global query filters for reads and centralised `SaveChanges` validation for writes, and requires a fail-closed request-scoped tenant context. It left open how that context is populated.

Ticket 2a needs the public slug path; ticket 2b adds the admin membership path. Public routes resolve by the clinic slug; admin routes resolve by the authenticated user's membership. The worker has no `HttpContext` and will use per-tenant scopes. The context must be write-once per request so a request cannot switch tenants mid-flight.

## Decision

Use a scoped tenant context with a read/write split, populated on HTTP by a minimal-API endpoint filter.

- `ITenantContext` exposes `Guid? TenantId` and `IsResolved`; `ITenantContextSetter` exposes `SetTenant(Guid)`. `TenantContext` implements both explicitly, so the setter is reachable only through the capability interface. It starts unresolved, rejects `Guid.Empty`, treats the same id as idempotent, and throws on re-tenanting.
- Public route groups use a slug-resolution endpoint filter: read the `slug` route value, resolve via `TenantResolver`, set the context, and return 404 when no tenant exists. Admin route groups in 2b will use a membership-resolution filter.
- A single `MapTenantGroup` helper creates a tenant route group, attaches the filter and marker metadata. Feature modules receive the already-filtered group. A startup guard enumerates `IEndpointRouteBuilder.DataSources` and fails fast if a route under a tenant prefix lacks the marker.
- Resolution and enforcement stay separate: the resolver finds the tenant; the filter sets the context; `AppDbContext` filters reads and validates writes; the worker sets the context directly in a per-tenant scope.
- `Tenant` (the registry) is not `ITenantScoped` and remains unfiltered; `Membership` and future tenant-owned tables implement `ITenantScoped`.

## Consequences

- Public and admin requests carry different resolution policies instead of one global middleware branching on path or authentication.
- The filter runs after routing and authorization, so 2b's membership filter can rely on the authenticated user.
- The opt-in risk is contained by the helper and the startup guard; the guard must be extended when a new tenant route group is introduced.
- Endpoint filters do not cover Razor Pages; the platform-level auth pages are not tenant-scoped.
- Implementation follows in ticket 2a; no schema change is required.
- Tests: context unit tests, resolver integration tests, endpoint-filter tests, isolation tests with tenants A and B, and a model guard that every `ITenantScoped` entity has a filter.

## Alternatives considered

- Middleware: runs globally, must branch on path and authentication, and makes ordering with authentication fragile. Rejected.
- Explicit service called by every handler: simple to read, but repeats boilerplate and is easy to forget. Kept for non-HTTP contexts such as the worker, not as the HTTP mechanism.
- A global endpoint filter activated by metadata: minimal APIs have no first-class global endpoint filter, and it replaces one opt-in with another. Rejected.
