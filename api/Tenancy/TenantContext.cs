namespace PracticeLab.Api.Tenancy;

public sealed class TenantContext : ITenantContext, ITenantContextSetter
{
    public Guid? TenantId { get; private set; }
    public bool IsResolved => TenantId is not null;

    // Explicit implementation: SetTenant is reachable only through
    // ITenantContextSetter, so read-only consumers cannot change the tenant.
    // Write-once per request: the first tenant wins; switching is an error.
    void ITenantContextSetter.SetTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant id must not be empty.", nameof(tenantId));

        if (TenantId is Guid current)
        {
            if (current == tenantId)
                return;

            throw new InvalidOperationException("The tenant context is already resolved to a different tenant.");
        }

        TenantId = tenantId;
    }
}