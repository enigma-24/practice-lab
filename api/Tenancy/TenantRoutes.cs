using Microsoft.AspNetCore.Routing.Patterns;

namespace PracticeLab.Api.Tenancy;

/// <summary>
/// Marker metadata on every endpoint created by <c>MapTenantGroup</c>. The startup guard keys
/// on it, so a route under the tenant prefix without it is a composition error (ADR 0009).
/// It carries no data: consumers test for the marker <em>type</em>, never for a particular
/// instance, so <see cref="Instance"/> is a convenience, not part of the contract.
/// </summary>
public sealed class TenantRouteMetadata
{
    private TenantRouteMetadata()
    {
    }

    public static TenantRouteMetadata Instance { get; } = new();
}

public static class TenantRoutes
{
    /// <summary>Base path shared by tenant route groups; the guard keys on this prefix.</summary>
    public const string RoutePrefix = "/api/tenants";

    /// <summary>The route value that carries the clinic slug.</summary>
    public const string SlugParameter = "slug";

    /// <summary>Prefix for public slug-resolved groups: <c>/api/tenants/{slug}</c>.</summary>
    public const string GroupPrefix = RoutePrefix + "/{" + SlugParameter + "}";

    /// <summary>
    /// Creates the public tenant route group: the <see cref="GroupPrefix"/> prefix, the
    /// slug-resolution filter that populates the tenant context, and the marker the startup
    /// guard looks for. Feature modules map their routes on the returned group.
    /// </summary>
    public static RouteGroupBuilder MapTenantGroup(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        return endpoints
            .MapGroup(GroupPrefix)
            .AddEndpointFilter<TenantSlugEndpointFilter>()
            .WithMetadata(TenantRouteMetadata.Instance);
    }

    /// <summary>
    /// Startup guard for the tenant route graph: every routed endpoint under
    /// <see cref="RoutePrefix"/> must carry <see cref="TenantRouteMetadata"/>, and a marked
    /// endpoint must carry the <c>slug</c> route value the filter reads. All violations are
    /// reported in one exception, so one startup run lists everything to fix.
    /// </summary>
    public static void EnsureTenantRoutesAreMarked(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        List<string> violations = [];

        foreach (EndpointDataSource dataSource in endpoints.DataSources)
        {
            foreach (Endpoint endpoint in dataSource.Endpoints)
            {
                // Endpoints without a route (custom middleware endpoints) have no route text
                // to judge; the guard only speaks about routed endpoints.
                if (endpoint is not RouteEndpoint routeEndpoint)
                    continue;

                // RawText can be null for a RoutePattern built without a text representation.
                string? rawText = routeEndpoint.RoutePattern.RawText;
                if (string.IsNullOrEmpty(rawText) || !IsUnderTenantPrefix(rawText))
                    continue;

                if (routeEndpoint.Metadata.GetMetadata<TenantRouteMetadata>() is null)
                {
                    violations.Add(
                        $"'{rawText}' is under {RoutePrefix} but was not created with MapTenantGroup, " +
                        "so it has no tenant filter.");
                }
                else if (!HasSlugParameter(routeEndpoint.RoutePattern))
                {
                    violations.Add(
                        $"'{rawText}' is marked as a tenant route but has no '{{{SlugParameter}}}' route value.");
                }
            }
        }

        if (violations.Count > 0)
        {
            throw new InvalidOperationException(
                "Tenant route validation failed:" + Environment.NewLine +
                string.Join(Environment.NewLine, violations.Select(violation => " - " + violation)));
        }
    }

    // Segment-aware: /api/tenantship must not count as an endpoint under /api/tenants.
    // ASP.NET Core routing is case-insensitive, so the comparison is too.
    private static bool IsUnderTenantPrefix(string rawText)
    {
        return rawText.Equals(RoutePrefix, StringComparison.OrdinalIgnoreCase)
            || rawText.StartsWith(RoutePrefix + "/", StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasSlugParameter(RoutePattern pattern)
    {
        return pattern.Parameters.Any(parameter =>
            string.Equals(parameter.Name, SlugParameter, StringComparison.OrdinalIgnoreCase));
    }
}
