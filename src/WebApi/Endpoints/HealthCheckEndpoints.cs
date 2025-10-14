using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace ICCorp.Login.WebApi.Endpoints;

/// <summary>
/// Health check endpoints for liveness and readiness probes
/// </summary>
public static class HealthCheckEndpoints
{
    public static void MapHealthCheckEndpoints(this IEndpointRouteBuilder app)
    {
        // Liveness probe - returns 200 if app is running
        app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }))
            .WithName("Health")
            .WithTags("Health")
            .WithOpenApi(operation =>
            {
                operation.Summary = "Liveness probe";
                operation.Description = "Returns 200 if the service is alive";
                return operation;
            })
            .ExcludeFromDescription(); // Don't show in main Swagger

        // Readiness probe - checks dependencies (MongoDB, Pub/Sub)
        app.MapHealthChecks("/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = WriteHealthCheckResponse
        })
        .WithName("Ready")
        .WithTags("Health")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Readiness probe";
            operation.Description = "Returns 200 if the service is ready to accept traffic (all dependencies healthy)";
            return operation;
        });

        // Detailed health check (for monitoring/debugging)
        app.MapHealthChecks("/health/detailed", new HealthCheckOptions
        {
            ResponseWriter = WriteHealthCheckResponse
        })
        .WithName("DetailedHealth")
        .WithTags("Health")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Detailed health check";
            operation.Description = "Returns detailed health status of all components";
            return operation;
        });
    }

    private static Task WriteHealthCheckResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";

        var result = JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            timestamp = DateTime.UtcNow,
            duration = report.TotalDuration,
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration,
                exception = e.Value.Exception?.Message,
                data = e.Value.Data
            })
        }, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });

        return context.Response.WriteAsync(result);
    }
}



