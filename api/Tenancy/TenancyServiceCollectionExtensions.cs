namespace PracticeLab.Api.Tenancy;

public static class TenancyServiceCollectionExtensions
{
    /// <summary>
    /// Registers the request-scoped tenant context and the slug resolver.
    /// Shared by the API host and the route-level tests so both use the same wiring.
    /// </summary>
    public static IServiceCollection AddTenancy(this IServiceCollection services)
    {
        // One TenantContext per request: the route filter writes it and every
        // AppDbContext in the request reads it, so they must share this instance.
        services.AddScoped<TenantContext>();

        // Forward both capabilities to the scoped instance above. Registering either
        // interface as its own implementation would create a second object, and the
        // filter would then write a context the DbContext never sees.
        services.AddScoped<ITenantContext>(provider => provider.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantContextSetter>(provider => provider.GetRequiredService<TenantContext>());

        // Scoped, not singleton: TenantResolver takes the scoped AppDbContext, and a
        // singleton would capture it for the lifetime of the application.
        services.AddScoped<TenantResolver>();

        return services;
    }
}
