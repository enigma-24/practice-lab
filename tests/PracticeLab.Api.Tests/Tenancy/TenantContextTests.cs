using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

public sealed class TenantContextTests
{
    [Fact]
    public void Unresolved_ExposesNoTenant()
    {
        TenantContext context = new();

        Assert.Null(context.TenantId);
        Assert.False(context.IsResolved);
    }

    [Fact]
    public void SetTenant_ResolvesTheTenant()
    {
        TenantContext context = new();
        ITenantContextSetter setter = context;
        Guid tenantId = Guid.NewGuid();

        setter.SetTenant(tenantId);

        Assert.Equal(tenantId, context.TenantId);
        Assert.True(context.IsResolved);
    }

    [Fact]
    public void SetTenant_EmptyGuid_ThrowsAndStaysUnresolved()
    {
        TenantContext context = new();
        ITenantContextSetter setter = context;

        Assert.Throws<ArgumentException>(() => setter.SetTenant(Guid.Empty));
        Assert.Null(context.TenantId);
        Assert.False(context.IsResolved);
    }

    [Fact]
    public void SetTenant_SameTenantTwice_IsIdempotent()
    {
        TenantContext context = new();
        ITenantContextSetter setter = context;
        Guid tenantId = Guid.NewGuid();

        setter.SetTenant(tenantId);
        setter.SetTenant(tenantId);

        Assert.Equal(tenantId, context.TenantId);
    }

    [Fact]
    public void SetTenant_DifferentTenant_ThrowsAndKeepsTheOriginal()
    {
        TenantContext context = new();
        ITenantContextSetter setter = context;
        Guid first = Guid.NewGuid();
        Guid second = Guid.NewGuid();
        setter.SetTenant(first);

        Assert.Throws<InvalidOperationException>(() => setter.SetTenant(second));
        Assert.Equal(first, context.TenantId);
        Assert.True(context.IsResolved);
    }
}
