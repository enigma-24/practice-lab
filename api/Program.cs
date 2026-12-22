using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using PracticeLab.Api.Data;
using PracticeLab.Api.Tenancy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    string connectionString = builder.Configuration.GetConnectionString("PracticeLab")
        ?? throw new InvalidOperationException("Connection string 'PracticeLab' is not configured.");
    options.UseNpgsql(connectionString);
});

// Scoped: one TenantContext per request. The tenant filter writes it and the
// AppDbContext reads it, so both must share this instance.
builder.Services.AddScoped<TenantContext>();
// Forward the read capability to the scoped instance above. Registering the
// interface separately would create a second object and break the sharing.
builder.Services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());

builder.Services.AddHealthChecks().AddCheck<PostgresHealthCheck>("postgres", tags: ["ready"]);

var app = builder.Build();

app.MapGet("/", () => "PracticeLab API");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.Run();

public partial class Program;
