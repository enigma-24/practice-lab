using PracticeLab.Api.Domain;

namespace PracticeLab.Api.Tenancy;

/// <summary>
/// Resolves the clinic slug on a tenant route and populates the request-scoped tenant
/// context before the handler runs. An unknown or unusable slug is a 404 and the
/// handler never runs, so the context stays unresolved and the query filter stays closed.
/// </summary>
public sealed class TenantSlugEndpointFilter(TenantResolver resolver, ITenantContextSetter setter)
    : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        string? slug = context.HttpContext.Request.RouteValues[TenantRoutes.SlugParameter] as string;

        // Missing, empty or whitespace: no lookup, no exception from normalization.
        if (string.IsNullOrWhiteSpace(slug))
            return Results.NotFound();

        Tenant? tenant = await resolver.ResolveBySlugAsync(slug, context.HttpContext.RequestAborted);

        if (tenant is null)
            return Results.NotFound();

        setter.SetTenant(tenant.Id);

        return await next(context);
    }
}
