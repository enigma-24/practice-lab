using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

public sealed class PostgresHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;
    public PostgresHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        string? connectionString = _configuration.GetConnectionString("PracticeLab");

        if (string.IsNullOrWhiteSpace(connectionString))
            return HealthCheckResult.Unhealthy("Connection string 'PracticeLab' is not configured.");

        try
        {
            await using NpgsqlConnection connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(ct);
            await using var command = new NpgsqlCommand("SELECT 1", connection);
            await command.ExecuteScalarAsync(ct);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL is unreachable.", ex);
        }
    }
}