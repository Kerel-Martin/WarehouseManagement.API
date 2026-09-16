using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace WarehouseManagement.API.Health;

public class ApplicationHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            HealthCheckResult.Healthy("Warehouse Management API is running"));
    }
}