namespace PracticeLab.Api.Tenancy;

/// <summary>
/// Write capability for populating the tenant context. Only the component that resolves the
/// tenant (the tenant endpoint filter, or test setup) should receive this interface; read-only
/// consumers take <see cref="ITenantContext"/> instead.
/// </summary>
public interface ITenantContextSetter
{
    /// <summary>
    /// Resolves the current scope to <paramref name="tenantId"/>. Write-once: repeating the
    /// same id is a no-op, a different id throws, and <see cref="Guid.Empty"/> is rejected.
    /// </summary>
    void SetTenant(Guid tenantId);
}