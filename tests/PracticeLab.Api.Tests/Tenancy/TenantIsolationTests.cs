using Microsoft.EntityFrameworkCore;
using PracticeLab.Api.Data;
using PracticeLab.Api.Domain;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

/// <summary>
/// Proves the isolation contract with tenants A and B: reads cannot cross the boundary,
/// writes cannot target another tenant (current or original TenantId), and an unresolved
/// context exposes nothing and accepts no tenant-scoped writes.
/// The cross-tenant update/delete tests use IgnoreQueryFilters to load the victim row — the
/// deliberate bypass permits only with tests — so the write guard is proven even
/// when the read filter is bypassed.
/// Each test seeds through short-lived contexts and then opens a new context for the request
/// under test: a context is one request, with its own tenant and change tracker, and the
/// seeds are already committed. After a failed save, verification also uses a fresh context
/// so it reads committed database state rather than the failed context's tracked entities.
/// </summary>
[Collection(PostgresFixture.CollectionName)]
public sealed class TenantIsolationTests(PostgresFixture fixture)
{
    [Fact]
    public async Task Reads_ResolvedContext_ReturnsOnlyOwnTenantRows()
    {
        (Tenant tenantA, AppUser userA) = await SeedTenantWithOwnerAsync();
        await SeedTenantWithOwnerAsync();

        // Seeds are committed through their own short-lived contexts. This new context is
        // the request under test: its own tenant and change tracker, reading committed state.
        await using AppDbContext dbA = fixture.CreateDbContext(tenantA.Id);

        List<Membership> memberships = await dbA.Memberships.ToListAsync();

        Membership membership = Assert.Single(memberships);
        Assert.Equal(tenantA.Id, membership.TenantId);
        Assert.Equal(userA.Id, membership.UserId);
    }

    [Fact]
    public async Task Reads_UnresolvedContext_ReturnsNoRows()
    {
        await SeedTenantWithOwnerAsync();

        // A fresh context is required here: the seeding contexts were resolved to their
        // tenant, while this overload starts unresolved, which is the case under test.
        await using AppDbContext db = fixture.CreateDbContext();

        List<Membership> memberships = await db.Memberships.ToListAsync();

        Assert.Empty(memberships);
    }

    [Fact]
    public async Task Reads_ResolvedContext_CannotFetchAnotherTenantsRow()
    {
        (Tenant tenantA, _) = await SeedTenantWithOwnerAsync();
        AppUser userB = (await SeedTenantWithOwnerAsync()).User;

        await using AppDbContext dbA = fixture.CreateDbContext(tenantA.Id);

        Membership? membership = await dbA.Memberships
            .SingleOrDefaultAsync(m => m.UserId == userB.Id);

        Assert.Null(membership);
    }

    [Fact]
    public async Task Writes_OtherTenantInsert_ThrowsAndPersistsNothing()
    {
        (Tenant tenantA, AppUser userA) = await SeedTenantWithOwnerAsync();
        (Tenant tenantB, _) = await SeedTenantWithOwnerAsync();

        await using (AppDbContext dbA = fixture.CreateDbContext(tenantA.Id))
        {
            dbA.Memberships.Add(new Membership
            {
                TenantId = tenantB.Id,
                UserId = userA.Id,
                Role = MembershipRole.FrontDesk
            });

            await Assert.ThrowsAsync<InvalidOperationException>(() => dbA.SaveChangesAsync());
        }

        await using AppDbContext dbB = fixture.CreateDbContext(tenantB.Id);
        bool persisted = await dbB.Memberships.AnyAsync(m => m.UserId == userA.Id);
        Assert.False(persisted);
    }

    [Fact]
    public async Task Writes_OtherTenantUpdate_ThrowsAndLeavesRowUnchanged()
    {
        (Tenant tenantA, _) = await SeedTenantWithOwnerAsync();
        (Tenant tenantB, AppUser userB) = await SeedTenantWithOwnerAsync();

        await using (AppDbContext dbA = fixture.CreateDbContext(tenantA.Id))
        {
            Membership membershipB = await dbA.Memberships
                .IgnoreQueryFilters()
                .SingleAsync(m => m.TenantId == tenantB.Id && m.UserId == userB.Id);

            membershipB.Role = MembershipRole.Practitioner;

            await Assert.ThrowsAsync<InvalidOperationException>(() => dbA.SaveChangesAsync());
        }

        await using AppDbContext dbB = fixture.CreateDbContext(tenantB.Id);
        Membership stored = await dbB.Memberships.SingleAsync(m => m.UserId == userB.Id);
        Assert.Equal(MembershipRole.Owner, stored.Role);
    }

    [Fact]
    public async Task Writes_OtherTenantDelete_ThrowsAndLeavesRowIntact()
    {
        (Tenant tenantA, _) = await SeedTenantWithOwnerAsync();
        (Tenant tenantB, AppUser userB) = await SeedTenantWithOwnerAsync();

        await using (AppDbContext dbA = fixture.CreateDbContext(tenantA.Id))
        {
            Membership membershipB = await dbA.Memberships
                .IgnoreQueryFilters()
                .SingleAsync(m => m.TenantId == tenantB.Id && m.UserId == userB.Id);

            dbA.Memberships.Remove(membershipB);

            await Assert.ThrowsAsync<InvalidOperationException>(() => dbA.SaveChangesAsync());
        }

        await using AppDbContext dbB = fixture.CreateDbContext(tenantB.Id);
        bool exists = await dbB.Memberships.AnyAsync(m => m.UserId == userB.Id);
        Assert.True(exists);
    }

    [Fact]
    public async Task Writes_UnresolvedContext_Throws()
    {
        (Tenant tenantA, _) = await SeedTenantWithOwnerAsync();
        AppUser newUser = await SeedUserAsync();

        await using AppDbContext db = fixture.CreateDbContext();
        db.Memberships.Add(new Membership
        {
            TenantId = tenantA.Id,
            UserId = newUser.Id,
            Role = MembershipRole.Practitioner
        });

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());

        await using AppDbContext dbA = fixture.CreateDbContext(tenantA.Id);
        bool persisted = await dbA.Memberships.AnyAsync(m => m.UserId == newUser.Id);
        Assert.False(persisted);
    }

    [Fact]
    public async Task Writes_OwnTenantInsert_Succeeds()
    {
        (Tenant tenantA, _) = await SeedTenantWithOwnerAsync();
        AppUser newUser = await SeedUserAsync();

        await using (AppDbContext dbA = fixture.CreateDbContext(tenantA.Id))
        {
            dbA.Memberships.Add(new Membership
            {
                TenantId = tenantA.Id,
                UserId = newUser.Id,
                Role = MembershipRole.Practitioner
            });

            await dbA.SaveChangesAsync();
        }

        await using AppDbContext dbCheck = fixture.CreateDbContext(tenantA.Id);
        Membership stored = await dbCheck.Memberships.SingleAsync(m => m.UserId == newUser.Id);
        Assert.Equal(MembershipRole.Practitioner, stored.Role);
    }

    // Not covered here: reassigning an existing row to another tenant by changing TenantId.
    // TenantId is part of Membership's composite key and identifying foreign key, so EF Core
    // itself rejects the change ("part of a key and so cannot be modified") before any
    // persistence. SaveChanges validation will still check the original TenantId as defence
    // in depth for future tenant-scoped entities whose TenantId is not part of the key
    // (for example Appointments); with the current model that path is unreachable.

    private async Task<(Tenant Tenant, AppUser User)> SeedTenantWithOwnerAsync()
    {
        Tenant tenant = await SeedTenantAsync();
        AppUser user = await SeedUserAsync();
        await SeedMembershipAsync(tenant.Id, user.Id, MembershipRole.Owner);

        return (tenant, user);
    }

    // The container database is shared across the collection, so every test seeds unique ids.
    private async Task<Tenant> SeedTenantAsync()
    {
        await using AppDbContext db = fixture.CreateDbContext();

        Tenant tenant = new()
        {
            Id = Guid.NewGuid(),
            Slug = TenantSlug.Normalize($"clinic-{Guid.NewGuid():N}"),
            Name = "Test Clinic",
            TimeZone = "America/New_York"
        };

        db.Tenants.Add(tenant);
        await db.SaveChangesAsync();

        return tenant;
    }

    private async Task<AppUser> SeedUserAsync()
    {
        await using AppDbContext db = fixture.CreateDbContext();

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

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user;
    }

    private async Task SeedMembershipAsync(Guid tenantId, Guid userId, MembershipRole role)
    {
        await using AppDbContext db = fixture.CreateDbContext(tenantId);

        db.Memberships.Add(new Membership
        {
            TenantId = tenantId,
            UserId = userId,
            Role = role
        });

        await db.SaveChangesAsync();
    }
}
