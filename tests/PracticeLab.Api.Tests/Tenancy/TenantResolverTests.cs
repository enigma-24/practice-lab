using PracticeLab.Api.Data;
using PracticeLab.Api.Domain;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

[Collection(PostgresFixture.CollectionName)]
public sealed class TenantResolverTests(PostgresFixture fixture)
{
    [Fact]
    public async Task ResolveBySlugAsync_ExistingTenant_ReturnsTenant()
    {
        string slug = UniqueSlug();
        Tenant seeded = await SeedTenantAsync(slug);

        await using AppDbContext dbContext = fixture.CreateDbContext();
        TenantResolver resolver = new(dbContext);

        Tenant? resolved = await resolver.ResolveBySlugAsync(slug);

        Tenant tenant = Assert.IsType<Tenant>(resolved);
        Assert.Equal(seeded.Id, tenant.Id);
        Assert.Equal(seeded.Slug, tenant.Slug);
        Assert.Equal(seeded.Name, tenant.Name);
    }

    [Fact]
    public async Task ResolveBySlugAsync_UnknownSlug_ReturnsNull()
    {
        await using AppDbContext dbContext = fixture.CreateDbContext();
        TenantResolver resolver = new(dbContext);

        Tenant? resolved = await resolver.ResolveBySlugAsync(UniqueSlug());

        Assert.Null(resolved);
    }

    [Fact]
    public async Task ResolveBySlugAsync_NormalizesInputBeforeLookup()
    {
        string slug = UniqueSlug();
        Tenant seeded = await SeedTenantAsync(slug);

        await using AppDbContext dbContext = fixture.CreateDbContext();
        TenantResolver resolver = new(dbContext);

        string noisySlug = $"  {slug.ToUpperInvariant()}  ";
        Tenant? resolved = await resolver.ResolveBySlugAsync(noisySlug);

        Tenant tenant = Assert.IsType<Tenant>(resolved);
        Assert.Equal(seeded.Id, tenant.Id);
    }

    private static string UniqueSlug()
    {
        return $"clinic-{Guid.NewGuid():N}";
    }

    private async Task<Tenant> SeedTenantAsync(string slug)
    {
        await using AppDbContext dbContext = fixture.CreateDbContext();

        Tenant tenant = new()
        {
            Id = Guid.NewGuid(),
            Slug = TenantSlug.Normalize(slug),
            Name = "Test Clinic",
            TimeZone = "America/New_York"
        };

        dbContext.Tenants.Add(tenant);
        await dbContext.SaveChangesAsync();

        return tenant;
    }
}