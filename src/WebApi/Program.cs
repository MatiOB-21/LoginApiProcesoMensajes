using FluentValidation;
using ICCorp.Login.Application.Commands;
using ICCorp.Login.Application.Handlers;
using ICCorp.Login.Application.Interfaces;
using ICCorp.Login.BuildingBlocks.Abstractions;
using ICCorp.Login.Infrastructure.Configuration;
using ICCorp.Login.Infrastructure.HealthChecks;
using ICCorp.Login.Infrastructure.Persistence;
using ICCorp.Login.Infrastructure.Repositories;
using ICCorp.Login.WebApi.Endpoints;
using ICCorp.Login.WebApi.Middleware;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
    .Enrich.WithProperty("ServiceName", builder.Configuration["ServiceName"] ?? "login-api-proceso-mensajes")
    .CreateLogger();

builder.Host.UseSerilog();

// Configuration Options
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection(MongoDbSettings.SectionName));
builder.Services.Configure<PubSubSettings>(
    builder.Configuration.GetSection(PubSubSettings.SectionName));

// Infrastructure
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddScoped<IRegistroLoginRepository, RegistroLoginRepository>();

// Application
builder.Services.AddScoped<GuardarRegistroLoginCommandHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<GuardarRegistroLoginCommandValidator>();

// BuildingBlocks
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICorrelationContext, CorrelationContext>();

// OpenTelemetry
var serviceName = builder.Configuration["ServiceName"] ?? "login-api-proceso-mensajes";
var serviceVersion = builder.Configuration["ServiceVersion"] ?? "1.0.0";

builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProvider =>
    {
        tracerProvider
            .SetResourceBuilder(ResourceBuilder.CreateDefault()
                .AddService(serviceName, serviceVersion: serviceVersion))
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation();

        var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
        if (!string.IsNullOrEmpty(otlpEndpoint))
        {
            tracerProvider.AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri(otlpEndpoint);
            });
        }
        else
        {
            tracerProvider.AddConsoleExporter();
        }
    });

// Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<MongoDbHealthCheck>("mongodb", tags: new[] { "ready" })
    .AddCheck<PubSubHealthCheck>("pubsub", tags: new[] { "ready" });

// API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Login Registro API",
        Version = "v1",
        Description = "API for processing login registration events from Google Cloud Pub/Sub"
    });
});

var app = builder.Build();

// Middleware
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("CorrelationId", httpContext.Items["CorrelationId"]);
    };
});

// Swagger (all environments for GCP - can restrict later)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Login Registro API v1");
    options.RoutePrefix = string.Empty; // Serve at root
});

// Map Endpoints
app.MapHealthCheckEndpoints();
app.MapLoginRegistrationEndpoints();

try
{
    Log.Information("Starting Login API Proceso Mensajes on {Environment}", builder.Environment.EnvironmentName);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

