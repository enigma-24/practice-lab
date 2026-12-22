using System.Reflection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using PracticeLab.Api.Domain;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext)
    : IdentityUserContext<AppUser, Guid>(options)
{
    // Injected, not created here, so the context reads the same scoped instance
    // the tenant filter writes. The read interface is deliberate: only the
    // filter receives ITenantContextSetter and can change the tenant.
    private ITenantContext TenantContext { get; } = tenantContext;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(user =>
        {
            user.Property(u => u.CreatedAtUtc).HasDefaultValueSql("now()");
        });

        builder.Entity<Tenant>(tenant =>
        {
            tenant.HasKey(t => t.Id);
            tenant.Property(t => t.Slug).HasMaxLength(100).IsRequired();
            tenant.HasIndex(t => t.Slug).IsUnique();
            tenant.Property(t => t.Name).HasMaxLength(200).IsRequired();
            tenant.Property(t => t.TimeZone).HasMaxLength(100).IsRequired();
            tenant.Property(t => t.CreatedAtUtc).HasDefaultValueSql("now()");
        });

        builder.Entity<Membership>(membership =>
        {
            membership.HasKey(m => new { m.TenantId, m.UserId });

            membership.Property(m => m.Role)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            membership.HasOne(m => m.Tenant)
                .WithMany()
                .HasForeignKey(m => m.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            membership.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            membership.HasIndex(m => m.UserId);

            membership.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_Memberships_Role",
                    "\"Role\" IN ('Owner', 'Practitioner', 'FrontDesk')"));
        });

        ApplyTenantQueryFilters(builder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder builder)
    {
        MethodInfo applyFilter = typeof(AppDbContext)
            .GetMethod(nameof(ApplyTenantQueryFilter), BindingFlags.Instance | BindingFlags.NonPublic)!;

        foreach (IMutableEntityType entityType in builder.Model.GetEntityTypes())
        {
            if (!typeof(ITenantScoped).IsAssignableFrom(entityType.ClrType))
                continue;

            applyFilter.MakeGenericMethod(entityType.ClrType).Invoke(this, new object[] { builder });
        }
    }

    private void ApplyTenantQueryFilter<TEntity>(ModelBuilder builder)
        where TEntity : class, ITenantScoped
    {
        // Fail-closed: an unresolved tenant (null) matches no rows. The explicit
        // null check is deliberate -- a bare TenantId == null comparison is NULL
        // in SQL, not false, and is easy to misread.
        builder.Entity<TEntity>().HasQueryFilter(
            "Tenant",
            entity => TenantContext.TenantId != null && entity.TenantId == TenantContext.TenantId);
    }

    // The base no-argument overloads dispatch to the bool overloads below, so
    // validation runs exactly once whichever SaveChanges shape is called.
    public override int SaveChanges()
    {
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateTenantScope();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ValidateTenantScope();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    // Write-side counterpart to the read filter: every tenant-scoped entry in this save
    // must belong to the resolved tenant. Runs before base.SaveChanges, so one invalid
    // entry aborts the whole save before any SQL is sent.
    // Bulk ExecuteUpdate/ExecuteDelete and raw SQL bypass SaveChanges and this guard;
    // they need their own review and tests.
    private void ValidateTenantScope()
    {
        // Snapshot once so every entry is judged against the same tenant.
        Guid? resolvedTenantId = TenantContext.TenantId;

        // Entries() runs DetectChanges first, so property edits are visible as Modified.
        foreach (EntityEntry entry in ChangeTracker.Entries())
        {
            // Tenants and users are global by design and have no TenantId to check.
            if (entry.Entity is not ITenantScoped tenantScoped)
                continue;

            // Only these states produce SQL. Unchanged writes nothing; Detached is not saved.
            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
                continue;

            // What the row would become.
            EnsureTenant(entry, tenantScoped.TenantId, "current");

            if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                // What the row was before this save. Without this, an update could adopt a
                // row from another tenant while making its current TenantId match ours.
                // Added entities are skipped because EF copies original = current for them.
                Guid originalTenantId = entry.OriginalValues.GetValue<Guid>(nameof(ITenantScoped.TenantId));
                EnsureTenant(entry, originalTenantId, "original");
            }
        }

        void EnsureTenant(EntityEntry entry, Guid entityTenantId, string valueKind)
        {
            string entityName = entry.Metadata.ClrType.Name;

            // Fail closed: without a resolved tenant, no tenant-scoped write is allowed,
            // even if the entity carries a plausible tenant id.
            if (resolvedTenantId is not Guid tenantId)
                throw new InvalidOperationException(
                    $"Cannot save the {valueKind} values of '{entityName}' because no tenant is resolved for this request.");

            // A default Guid is never a legitimate tenant; fail before the FK error.
            if (entityTenantId == Guid.Empty)
                throw new InvalidOperationException(
                    $"Cannot save the {valueKind} values of '{entityName}' with an empty tenant id.");

            // The cross-tenant case: the row belongs to a different tenant than the request.
            if (entityTenantId != tenantId)
                throw new InvalidOperationException(
                    $"Cannot save the {valueKind} values of '{entityName}' for tenant {entityTenantId} " +
                    $"while the request is scoped to tenant {tenantId}.");
        }
    }
}
