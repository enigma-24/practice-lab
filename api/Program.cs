using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using PracticeLab.Api.Data;
using PracticeLab.Api.Authentication;
using PracticeLab.Api.Tenancy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    string connectionString = builder.Configuration.GetConnectionString("PracticeLab")
        ?? throw new InvalidOperationException("Connection string 'PracticeLab' is not configured.");
    // Register OpenIddict's EF entities alongside Identity in this context.
    options.UseNpgsql(connectionString).UseOpenIddict();
});

// Scoped tenant context plumbing: one TenantContext per request, shared by the
// tenant filter, the DbContext and the resolver.
builder.Services.AddTenancy();
builder.Services.AddStaffAuthentication(builder.Environment);

builder.Services.AddHealthChecks().AddCheck<PostgresHealthCheck>("postgres", tags: ["ready"]);

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "PracticeLab API");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

// Fail startup if a tenant route was mapped without MapTenantGroup.
// Must run after every route is mapped: the guard reads the endpoint graph as
// it exists at call time.
app.EnsureTenantRoutesAreMarked();

app.Run();

public partial class Program;
