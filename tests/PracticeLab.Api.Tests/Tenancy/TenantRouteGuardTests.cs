using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.Primitives;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

/// <summary>
/// Guards the composition invariant behind ADR 0009: a route under the tenant prefix must be
/// created by MapTenantGroup (marker metadata), and a marked route must carry the slug route
/// value. The guard runs at startup so a forgotten helper fails the app instead of silently
/// serving an unresolved tenant context.
/// </summary>
public sealed class TenantRouteGuardTests
{
    [Fact]
    public void UnmarkedRouteUnderTenantPrefix_Throws()
    {
        using WebApplication app = CreateApp(routes =>
            routes.MapGet("/api/tenants/{slug}/probe", () => "ok"));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => app.EnsureTenantRoutesAreMarked());

        Assert.Contains("/api/tenants/{slug}/probe", error.Message);
        Assert.Contains("MapTenantGroup", error.Message);
    }

    [Fact]
    public void MarkedRouteUnderTenantPrefix_Passes()
    {
        using WebApplication app = CreateApp(routes =>
        {
            routes.MapGroup(TenantRoutes.GroupPrefix)
                .WithMetadata(TenantRouteMetadata.Instance)
                .MapGet("/probe", () => "ok");
        });

        app.EnsureTenantRoutesAreMarked();
    }

    [Fact]
    public void LookalikePrefixes_AreNotTenantRoutes()
    {
        using WebApplication app = CreateApp(routes =>
        {
            routes.MapGet("/api/tenantship/probe", () => "ok");
            routes.MapGet("/api/tenant/probe", () => "ok");
        });

        app.EnsureTenantRoutesAreMarked();
    }

    [Fact]
    public void MarkedRouteWithoutSlugParameter_Throws()
    {
        using WebApplication app = CreateApp(routes =>
        {
            routes.MapGroup("/api/tenants/fixed")
                .WithMetadata(TenantRouteMetadata.Instance)
                .MapGet("/probe", () => "ok");
        });

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => app.EnsureTenantRoutesAreMarked());

        Assert.Contains("/api/tenants/fixed/probe", error.Message);
        Assert.Contains(TenantRoutes.SlugParameter, error.Message);
    }

    [Fact]
    public void EndpointWithoutRoutePattern_IsIgnored()
    {
        using WebApplication app = CreateApp(routes =>
        {
            IEndpointRouteBuilder routeBuilder = routes;
            routeBuilder.DataSources.Add(new StubEndpointDataSource(
                new Endpoint(_ => Task.CompletedTask, EndpointMetadataCollection.Empty, "no-route")));
        });

        app.EnsureTenantRoutesAreMarked();
    }

    [Fact]
    public void RoutePatternWithoutRawText_IsIgnored()
    {
        RoutePattern pattern = RoutePatternFactory.Pattern(
            RoutePatternFactory.Segment(RoutePatternFactory.LiteralPart("api")));

        using WebApplication app = CreateApp(routes =>
        {
            IEndpointRouteBuilder routeBuilder = routes;
            routeBuilder.DataSources.Add(new StubEndpointDataSource(
                new RouteEndpoint(
                    _ => Task.CompletedTask,
                    pattern,
                    order: 0,
                    EndpointMetadataCollection.Empty,
                    displayName: "no-raw-text")));
        });

        app.EnsureTenantRoutesAreMarked();
    }

    [Fact]
    public void MultipleViolations_AreAllReported()
    {
        using WebApplication app = CreateApp(routes =>
        {
            routes.MapGet("/api/tenants/{slug}/first", () => "ok");
            routes.MapGet("/api/tenants/{slug}/second", () => "ok");
        });

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => app.EnsureTenantRoutesAreMarked());

        Assert.Contains("/api/tenants/{slug}/first", error.Message);
        Assert.Contains("/api/tenants/{slug}/second", error.Message);
    }

    [Fact]
    public void TenantPrefix_IsMatchedCaseInsensitively()
    {
        using WebApplication app = CreateApp(routes =>
            routes.MapGet("/API/TENANTS/{slug}/probe", () => "ok"));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => app.EnsureTenantRoutesAreMarked());

        Assert.Contains("/API/TENANTS/{slug}/probe", error.Message);
    }

    [Fact]
    public void SlugParameter_IsMatchedCaseInsensitively()
    {
        using WebApplication app = CreateApp(routes =>
        {
            routes.MapGroup("/api/tenants/{SLUG}")
                .WithMetadata(TenantRouteMetadata.Instance)
                .MapGet("/probe", () => "ok");
        });

        app.EnsureTenantRoutesAreMarked();
    }

    private static WebApplication CreateApp(Action<WebApplication> mapRoutes)
    {
        WebApplication app = WebApplication.CreateBuilder().Build();
        mapRoutes(app);
        return app;
    }

    private sealed class StubEndpointDataSource(params Endpoint[] endpoints) : EndpointDataSource
    {
        public override IReadOnlyList<Endpoint> Endpoints => endpoints;

        public override IChangeToken GetChangeToken() => new CancellationChangeToken(CancellationToken.None);
    }
}
