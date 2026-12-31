using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using PracticeLab.Api.Data;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

/// <summary>
/// Direct tests for the filter's short-circuit paths, which never reach the database: a
/// missing, empty or whitespace slug is a 404, the handler is not called and the context
/// stays unresolved. The database-backed paths (known and unknown slugs) are covered through
/// the HTTP pipeline in <see cref="TenantRouteGroupTests"/>, because a request whose slug is
/// empty may be rejected by routing before the filter runs.
/// </summary>
public sealed class TenantSlugEndpointFilterTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UnusableSlug_Returns404WithoutCallingHandler(string? slug)
    {
        using AppDbContext db = CreateDbContext();
        TenantContext tenantContext = new();
        TenantSlugEndpointFilter filter = new(new TenantResolver(db), tenantContext);

        DefaultHttpContext httpContext = new();
        httpContext.Request.RouteValues = new RouteValueDictionary();
        if (slug is not null)
            httpContext.Request.RouteValues[TenantRoutes.SlugParameter] = slug;

        bool handlerCalled = false;
        EndpointFilterDelegate next = _ =>
        {
            handlerCalled = true;
            return ValueTask.FromResult<object?>(Results.Ok());
        };

        object? outcome = await filter.InvokeAsync(
            new DefaultEndpointFilterInvocationContext(httpContext), next);

        IResult result = Assert.IsAssignableFrom<IResult>(outcome);
        IStatusCodeHttpResult statusResult = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, statusResult.StatusCode);
        Assert.False(handlerCalled);
        Assert.False(tenantContext.IsResolved);
    }

    private static AppDbContext CreateDbContext()
    {
        // This path never opens a connection, so the string needs no credentials. Keep
        // credentials out of committed files.
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=filter_tests")
            .UseOpenIddict()
            .Options;

        return new AppDbContext(options, new TenantContext());
    }
}
