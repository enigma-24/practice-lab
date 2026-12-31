using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PracticeLab.Api.Data;
using PracticeLab.Api.Domain;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

/// <summary>
/// End-to-end tests for the HTTP path: a request to a tenant route group resolves the slug,
/// populates the scoped tenant context, and the handler's AppDbContext queries are filtered by
/// that tenant. Each test builds its own host on the shared container, using the same
/// AddTenancy wiring as Program.
/// </summary>
[Collection(PostgresFixture.CollectionName)]
public sealed class TenantRouteGroupTests(PostgresFixture fixture)
{
    [Fact]
    public async Task ValidSlug_SetsContextAndFiltersHandlerQueries()
    {
        (Tenant tenant, _) = await SeedTenantWithOwnerAsync();

        await using WebApplication app = await StartAppAsync();
        HttpClient client = app.GetTestClient();

        HttpResponseMessage response = await client.GetAsync($"/api/tenants/{tenant.Slug}/probe");

        response.EnsureSuccessStatusCode();
        ProbeResponse? body = await response.Content.ReadFromJsonAsync<ProbeResponse>();
        Assert.NotNull(body);
        Assert.Equal(tenant.Id, body.TenantId);
        Assert.Equal(1, body.MembershipCount);
    }

    [Fact]
    public async Task UnknownSlug_Returns404()
    {
        await using WebApplication app = await StartAppAsync();
        HttpClient client = app.GetTestClient();

        HttpResponseMessage response = await client.GetAsync(
            $"/api/tenants/unknown-{Guid.NewGuid():N}/probe");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ConsecutiveRequests_EachResolveTheirOwnTenant()
    {
        (Tenant tenantA, _) = await SeedTenantWithOwnerAsync();
        (Tenant tenantB, _) = await SeedTenantWithOwnerAsync();

        await using WebApplication app = await StartAppAsync();
        HttpClient client = app.GetTestClient();

        ProbeResponse? first = await client.GetFromJsonAsync<ProbeResponse>(
            $"/api/tenants/{tenantA.Slug}/probe");
        ProbeResponse? second = await client.GetFromJsonAsync<ProbeResponse>(
            $"/api/tenants/{tenantB.Slug}/probe");

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(tenantA.Id, first.TenantId);
        Assert.Equal(tenantB.Id, second.TenantId);
        Assert.Equal(1, first.MembershipCount);
        Assert.Equal(1, second.MembershipCount);
    }

    /// <summary>
    /// Builds a host with the production tenancy wiring and a probe endpoint on the tenant
    /// group. The probe returns the resolved tenant id and a tenant-scoped count, so a
    /// response proves the filter, the context and the query filter all agree.
    /// </summary>
    private async Task<WebApplication> StartAppAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(fixture.ConnectionString).UseOpenIddict());
        builder.Services.AddTenancy();

        WebApplication app = builder.Build();

        app.MapTenantGroup().MapGet("/probe", async (ITenantContext tenant, AppDbContext db) =>
            Results.Ok(new ProbeResponse(tenant.TenantId, await db.Memberships.CountAsync())));

        // Also proves MapTenantGroup attaches the marker the guard requires.
        app.EnsureTenantRoutesAreMarked();

        await app.StartAsync();
        return app;
    }

    private async Task<(Tenant Tenant, AppUser User)> SeedTenantWithOwnerAsync()
    {
        await using AppDbContext db = fixture.CreateDbContext();

        Tenant tenant = new()
        {
            Id = Guid.NewGuid(),
            Slug = TenantSlug.Normalize($"clinic-{Guid.NewGuid():N}"),
            Name = "Test Clinic",
            TimeZone = "America/New_York"
        };

        string suffix = Guid.NewGuid().ToString("N");
        string userName = $"user-{suffix}";
        string email = $"user-{suffix}@example.test";
        AppUser user = new()
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            NormalizedUserName = userName.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant()
        };

        db.Tenants.Add(tenant);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        // The membership is tenant-scoped, so it must be written with a resolved context.
        await using AppDbContext tenantDb = fixture.CreateDbContext(tenant.Id);
        tenantDb.Memberships.Add(new Membership
        {
            TenantId = tenant.Id,
            UserId = user.Id,
            Role = MembershipRole.Owner
        });
        await tenantDb.SaveChangesAsync();

        return (tenant, user);
    }

    private sealed record ProbeResponse(Guid? TenantId, int MembershipCount);
}
