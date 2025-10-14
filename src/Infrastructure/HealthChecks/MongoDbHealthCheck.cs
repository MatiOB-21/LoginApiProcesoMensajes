using ICCorp.Login.Infrastructure.Persistence;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ICCorp.Login.Infrastructure.HealthChecks;

/// <summary>
/// Health check for MongoDB connectivity
/// </summary>
public class MongoDbHealthCheck : IHealthCheck
{
    private readonly MongoDbContext _context;

    public MongoDbHealthCheck(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var isHealthy = await _context.PingAsync(cancellationToken);
            
            return isHealthy
                ? HealthCheckResult.Healthy("MongoDB is responding")
                : HealthCheckResult.Unhealthy("MongoDB ping failed");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "MongoDB health check failed",
                exception: ex);
        }
    }
}



