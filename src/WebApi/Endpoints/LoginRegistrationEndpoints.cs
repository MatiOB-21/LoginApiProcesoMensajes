using ICCorp.Login.Application.Commands;
using ICCorp.Login.Application.Handlers;
using System.Text.Json;

namespace ICCorp.Login.WebApi.Endpoints;

/// <summary>
/// Endpoints for login registration processing
/// </summary>
public static class LoginRegistrationEndpoints
{
    public static void MapLoginRegistrationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/login-registrations")
            .WithTags("Login Registrations")
            .WithOpenApi();

        // Pub/Sub push endpoint
        group.MapPost("/process", async (
            HttpContext context,
            GuardarRegistroLoginCommandHandler handler,
            ILogger<Program> logger) =>
        {
            try
            {
                // Read Pub/Sub push message
                using var reader = new StreamReader(context.Request.Body);
                var body = await reader.ReadToEndAsync();
                
                logger.LogDebug("Received Pub/Sub message: {Body}", body);

                // Parse Pub/Sub envelope
                var pubsubMessage = JsonSerializer.Deserialize<PubSubPushMessage>(body);
                if (pubsubMessage?.Message?.Data == null)
                {
                    logger.LogWarning("Invalid Pub/Sub message format");
                    return Results.BadRequest(new { error = "Invalid Pub/Sub message format" });
                }

                // Decode Base64 data
                var messageData = Convert.FromBase64String(pubsubMessage.Message.Data);
                var messageJson = System.Text.Encoding.UTF8.GetString(messageData);
                
                logger.LogDebug("Decoded message: {MessageJson}", messageJson);

                // Deserialize to command
                var command = JsonSerializer.Deserialize<GuardarRegistroLoginCommand>(messageJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (command == null)
                {
                    logger.LogWarning("Failed to deserialize command");
                    return Results.BadRequest(new { error = "Invalid message payload" });
                }

                // Process command
                var result = await handler.HandleAsync(command, context.RequestAborted);

                if (result.IsSuccess)
                {
                    return Results.Ok(new { message = "Login registration processed successfully" });
                }

                logger.LogWarning("Command processing failed: {Error}", result.Error);
                return Results.BadRequest(new { error = result.Error });
            }
            catch (JsonException ex)
            {
                logger.LogError(ex, "JSON deserialization error");
                return Results.BadRequest(new { error = "Invalid JSON format" });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing login registration");
                return Results.Problem(
                    title: "Internal server error",
                    detail: "An error occurred while processing the login registration",
                    statusCode: 500);
            }
        })
        .WithName("ProcessLoginRegistration")
        .WithSummary("Process login registration from Pub/Sub")
        .WithDescription("Receives login registration events from Google Cloud Pub/Sub push subscription")
        .Produces(200)
        .Produces(400)
        .Produces(500);

        // Direct HTTP endpoint (for testing/manual submission)
        group.MapPost("/submit", async (
            GuardarRegistroLoginCommand command,
            GuardarRegistroLoginCommandHandler handler,
            ILogger<Program> logger) =>
        {
            try
            {
                var result = await handler.HandleAsync(command);

                if (result.IsSuccess)
                {
                    return Results.Ok(new { message = "Login registration saved successfully" });
                }

                return Results.BadRequest(new { error = result.Error });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error submitting login registration");
                return Results.Problem(
                    title: "Internal server error",
                    detail: "An error occurred while submitting the login registration",
                    statusCode: 500);
            }
        })
        .WithName("SubmitLoginRegistration")
        .WithSummary("Submit login registration directly")
        .WithDescription("Direct HTTP endpoint for submitting login registration (for testing)")
        .Produces(200)
        .Produces(400)
        .Produces(500);
    }

    // Pub/Sub push message format
    private record PubSubPushMessage(PubSubMessage? Message, string? Subscription);
    private record PubSubMessage(string? Data, Dictionary<string, string>? Attributes, string? MessageId);
}



