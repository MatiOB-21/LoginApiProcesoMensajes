using Google.Cloud.PubSub.V1;
using ICCorp.Login.Infrastructure.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace ICCorp.Login.Infrastructure.HealthChecks;

/// <summary>
/// Health check for Google Cloud Pub/Sub connectivity
/// </summary>
public class PubSubHealthCheck : IHealthCheck
{
    private readonly PubSubSettings _settings;

    public PubSubHealthCheck(IOptions<PubSubSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(_settings.ProjectId) || string.IsNullOrEmpty(_settings.TopicId))
            {
                return HealthCheckResult.Degraded("Pub/Sub not configured");
            }

            var topicName = TopicName.FromProjectTopic(_settings.ProjectId, _settings.TopicId);
            var publisher = await PublisherClient.CreateAsync(topicName);
            
            // Just verify we can create the client - no actual message sent
            return HealthCheckResult.Healthy("Pub/Sub publisher is ready");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Pub/Sub health check failed",
                exception: ex);
        }
    }
}



