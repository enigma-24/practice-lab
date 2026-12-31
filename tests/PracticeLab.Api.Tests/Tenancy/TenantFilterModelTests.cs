using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using PracticeLab.Api.Data;
using PracticeLab.Api.Domain;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

/// <summary>
/// Guards the enforcement invariant at the model level: every ITenantScoped entity carries
/// the named "Tenant" filter, and the unfiltered Tenants registry does not.
/// </summary>
public sealed class TenantFilterModelTests
{
    [Fact]
    public void EveryTenantScopedEntity_HasNamedTenantFilter()
    {
        using AppDbContext db = CreateContext();

        List<Type> scopedTypes = db.Model.GetEntityTypes()
            .Select(entityType => entityType.ClrType)
            .Where(type => typeof(ITenantScoped).IsAssignableFrom(type))
            .ToList();

        Assert.NotEmpty(scopedTypes);

        foreach (Type scopedType in scopedTypes)
        {
            IEntityType entityType = db.Model.FindEntityType(scopedType)!;

            Assert.Contains(
                entityType.GetDeclaredQueryFilters(),
                filter => filter.Key == "Tenant");
        }
    }

    [Fact]
    public void TenantRegistry_IsNotTenantFiltered()
    {
        using AppDbContext db = CreateContext();

        IEntityType entityType = db.Model.FindEntityType(typeof(Tenant))!;

        Assert.DoesNotContain(
            entityType.GetDeclaredQueryFilters(),
            filter => filter.Key == "Tenant");
    }

    private static AppDbContext CreateContext()
    {
        // No connection is made, so the string needs no credentials. Keep
        // credentials out of committed files: use user secrets or environment
        // variables for anything that actually connects.
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model_tests")
            .UseOpenIddict()
            .Options;

        return new AppDbContext(options, new TenantContext());
    }
}
