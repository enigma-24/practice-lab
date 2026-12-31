using Microsoft.EntityFrameworkCore;
using PracticeLab.Api.Data;
using PracticeLab.Api.Tenancy;
using Testcontainers.PostgreSql;

namespace PracticeLab.Api.Tests.Tenancy;

public sealed class PostgresFixture : IAsyncLifetime
{
    public const string CollectionName = "postgres";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17").WithDatabase("practicelab_tests").Build();

    /// <summary>Connection string for tests that build their own host against this container.</summary>
    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using AppDbContext db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }

    public AppDbContext CreateDbContext()
    {
        // Unresolved: used by migrations and registry lookups, where no tenant
        // is meaningful (Tenants itself is not tenant-scoped).
        return CreateDbContext(new TenantContext());
    }

    public AppDbContext CreateDbContext(Guid tenantId)
    {
        // One fresh TenantContext per context models one request per context,
        // matching the scoped lifetime DI gives it in the application.
        TenantContext tenantContext = new();

        // SetTenant is an explicit interface implementation; the cast is the
        // write doorway the tenant filter uses, not a back door.
        ((ITenantContextSetter)tenantContext).SetTenant(tenantId);

        return CreateDbContext(tenantContext);
    }

    private AppDbContext CreateDbContext(TenantContext tenantContext)
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                                                    .UseNpgsql(_container.GetConnectionString())
                                                    .UseOpenIddict()
                                                    .Options;

        return new AppDbContext(options, tenantContext);
    }
}

[CollectionDefinition(PostgresFixture.CollectionName)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
}