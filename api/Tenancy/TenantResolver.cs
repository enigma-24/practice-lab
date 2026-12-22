using Microsoft.EntityFrameworkCore;
using PracticeLab.Api.Data;
using PracticeLab.Api.Domain;

namespace PracticeLab.Api.Tenancy;

public sealed class TenantResolver(AppDbContext db)
{
    public Task<Tenant?> ResolveBySlugAsync(string slug, CancellationToken ct = default)
    {
        string normalizedSlug = TenantSlug.Normalize(slug);

        return db.Tenants.AsNoTracking().SingleOrDefaultAsync(tenant => tenant.Slug == normalizedSlug, ct);
    }
}