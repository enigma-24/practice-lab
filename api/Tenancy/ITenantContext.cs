namespace PracticeLab.Api.Tenancy;

/// <summary>
/// Read-only view of the tenant resolved for the current scope (normally one HTTP request).
/// Unresolved by default: consumers must treat a null <see cref="TenantId"/> as "no access",
/// never as "all tenants".
/// </summary>
public interface ITenantContext
{
    /// <summary>The resolved tenant id, or <c>null</c> when the scope has not been resolved.</summary>
    Guid? TenantId { get; }

    /// <summary>Whether a tenant has been resolved for this scope.</summary>
    bool IsResolved { get; }
}