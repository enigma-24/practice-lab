# ADR 0001: Identity and authentication

- Status: accepted; client-account clause superseded by ADR 0008 (v1.5 onward)
- Date: 2026-12-01
- Deciders: author

## Context

The product is multi-tenant with roles (owner, practitioner, front desk) and a public, unauthenticated booking page. The learning goals include OIDC and auth.

## Decision

Use ASP.NET Core Identity with OpenIddict for OIDC-compliant tokens.

- One identity store; tenant membership is an application concern (a user may belong to more than one tenant).
- The **membership table is authoritative for tenant roles**. Access tokens carry identity claims (`sub`, standard claims) but not role claims; the API resolves the active tenant and checks membership per request.
- The admin SPA is a public OIDC client using **authorization code + PKCE**; access tokens live in memory and refresh tokens rotate. A BFF is the production-hardening path but is not built in v1.
- The authorization-server pages (login, logout, confirm email, forgot/reset password) are **server-rendered Razor Pages in the API**. A minimal React client completes PKCE, calls `/api/me`, displays the tenant and logs out.
- OIDC is staff-only: the public booking page stays anonymous, clients never get accounts, and there is one client (`admin-web`).
- Email confirmation, password reset and a password-changed notification are in scope (transport in ADR 0006).
- Tenant switching, token lifetimes, password policy and lockout are ticket-2 implementation details.

## Consequences

- Fully in the .NET stack; no external IdP cost or dependency.
- We own password policy, email confirmation and token lifetimes.
- The token does not carry stale role claims; authorization reads the membership table.
- Implemented with `IdentityUserContext<AppUser, Guid>`: Identity's user store (users, claims, logins, tokens) without Identity role tables; membership roles remain authoritative.
- More code than a hosted IdP; acceptable for the learning goal.
- The BFF hardening path is documented but deferred.
- No self-service sign-up, invitations, email-change verification, 2FA or login alerts in v1.

## Alternatives considered

- Keycloak in Docker: a real external IdP and strong OIDC learning, but another service to run and operate.
- Auth0 / Entra External ID: less code, but a hosted dependency and less of the learning.
- ASP.NET Core Identity with cookies only: simplest, but drops the OIDC learning goal.
- Duende IdentityServer: mature, but licence fees above a revenue threshold.
