using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Data;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddUserSecrets<AppDbContextFactory>()
            .AddEnvironmentVariables()
            .Build();

        string connectionString = configuration.GetConnectionString("PracticeLab")
            ?? throw new InvalidOperationException(
                "Connection string 'PracticeLab' is not configured. Set it with " +
                "'dotnet user-secrets set \"ConnectionStrings:PracticeLab\" \"...\" --project api' " +
                "or the ConnectionStrings__PracticeLab environment variable.");

        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .UseOpenIddict()
            .Options;

        // Design time has no request and therefore no tenant. The unresolved
        // default keeps the context fail-closed; migrations build the model,
        // not tenant data.
        return new AppDbContext(options, new TenantContext());
    }
}
