# ADR 0007: .NET version

- Status: accepted
- Date: 2026-12-02
- Deciders: author

## Context

PracticeLab uses a .NET API and a .NET worker. The runtime version must be chosen before scaffolding: it fixes the target framework, container images and CI setup. The project runs on a personal practice budget and needs a supported LTS release for the length of v1 and v1.5.

## Decision

Use **.NET 10 LTS** for the API and worker.

- Target framework: `net10.0`.
- Container images: `mcr.microsoft.com/dotnet/sdk:10.0` for build, `mcr.microsoft.com/dotnet/aspnet:10.0` for the API, `mcr.microsoft.com/dotnet/runtime:10.0` for the worker.
- CI: `actions/setup-dotnet` with `10.0.x`; local SDK pinned in `global.json` at `10.0.400` with `latestFeature` roll-forward.
- No preview or release-candidate features.

## Consequences

- Supported through November 2028, covering the planned v1 and v1.5 work.
- One runtime for API, worker and tests; no cross-version compatibility work.
- The scaffold and CI are tied to a current SDK; an upgrade is a deliberate future change.
- Local development and CI must both have .NET 10 available.

## Alternatives considered

- **.NET 8 LTS** — the previous LTS, but its support ends in November 2026, so it would need an upgrade during v1.
- **.NET 9 STS** — out of support by the time of this decision; unsuitable for a project meant to run for months.
- **.NET 10 preview** — not appropriate for a baseline; the stable LTS is available.
