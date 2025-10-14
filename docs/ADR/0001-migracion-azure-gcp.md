# ADR 0001: Migration from Azure Functions to GCP Cloud Run

**Status:** Accepted  
**Date:** 2025-10-13  
**Decision Makers:** Engineering Team  

## Context

We need to migrate the existing Azure Functions-based login registration message processing system to Google Cloud Platform (GCP) while modernizing the architecture to follow Clean Architecture principles and SOLID design patterns.

### Current System (Azure)
- **Azure Function:** `ProcesoRegistroLogin` - Service Bus Queue Trigger
- **Storage:** MongoDB (Mongo API)
- **Messaging:** Azure Service Bus Queue (`queue_registro_login`)
- **Monitoring:** Application Insights
- **Runtime:** .NET 6, Azure Functions v4

### Business Requirements
- Maintain MongoDB as the data store
- Enable structured logging for observability
- Implement proper health checks for container orchestration
- Follow Clean Architecture and SOLID principles
- Support CI/CD automation
- Ensure production-grade security and reliability

## Decision

### 1. Service Mapping: Azure → GCP

| Azure Service | GCP Service | Reasoning |
|--------------|-------------|-----------|
| Azure Functions (Service Bus Trigger) | **Cloud Run with Pub/Sub Push Subscription** | Stateless, event-driven, scales to zero, cost-effective for message processing |
| Azure Service Bus | **Google Cloud Pub/Sub** | Managed message queue with push/pull, at-least-once delivery guarantee |
| Application Insights | **Cloud Logging + Cloud Monitoring + Cloud Trace** | Native GCP observability stack with OpenTelemetry support |
| Azure Key Vault | **Secret Manager** | Secure secret storage with IAM integration |
| Timer Triggers (future) | **Cloud Scheduler → Pub/Sub** | Cron-based triggers publishing to Pub/Sub topics |

### 2. Architecture Pattern: Clean Architecture

```
┌─────────────────────────────────────────────────────────┐
│                       WebApi                            │
│  (ASP.NET Core Minimal API - Cloud Run Container)      │
│  - HTTP endpoints                                       │
│  - Pub/Sub push subscriptions                          │
│  - Health checks (/health, /ready)                     │
│  - Middleware (correlation, logging, exception)        │
└────────────────────┬────────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────────┐
│                   Application                           │
│  (Use Cases / Command Handlers)                        │
│  - GuardarRegistroLoginCommandHandler                  │
│  - Validation (FluentValidation)                       │
│  - DTOs & Commands                                      │
└────────────────────┬────────────────────────────────────┘
                     │
        ┌────────────┴────────────┐
        │                         │
┌───────▼──────┐         ┌────────▼─────────┐
│   Domain     │         │  Infrastructure  │
│              │         │                  │
│ - Entities   │◄────────┤ - MongoDbContext │
│ - Value Objs │         │ - Repositories   │
│ - Validators │         │ - PubSubPublisher│
│              │         │ - HealthChecks   │
└──────────────┘         └──────────────────┘
                                 │
                    ┌────────────┴────────────┐
                    │                         │
              ┌─────▼──────┐          ┌──────▼──────┐
              │  MongoDB   │          │  Pub/Sub    │
              │  (Atlas)   │          │  (Topics)   │
              └────────────┘          └─────────────┘
```

**Layer Responsibilities:**
- **Domain:** Pure business logic, entities with validations, no dependencies
- **Application:** Use cases, command handlers, interfaces (ports)
- **Infrastructure:** Concrete implementations (adapters) - MongoDB, Pub/Sub, logging
- **WebApi:** HTTP API, Pub/Sub receivers, presentation concerns
- **BuildingBlocks:** Shared abstractions (ICorrelationContext, result patterns)

### 3. Function Migration Map

| Azure Function | GCP Service | Endpoint/Handler | Notes |
|----------------|-------------|------------------|-------|
| `ProcesoRegistroLogin` (ServiceBusTrigger: `queue_registro_login`) | Cloud Run HTTP Endpoint | `POST /api/v1/login-registrations/process` (Pub/Sub Push) | Receives Pub/Sub push messages, validates, saves to MongoDB |

**New Endpoints:**
- `GET /health` - Liveness probe (returns 200 if app is running)
- `GET /ready` - Readiness probe (checks MongoDB + Pub/Sub connectivity)
- `POST /api/v1/login-registrations/process` - Pub/Sub push endpoint (replaces Service Bus trigger)

### 4. Technology Decisions

| Component | Technology | Version | Justification |
|-----------|-----------|---------|---------------|
| Runtime | .NET | 8.0 | Latest LTS, improved performance, C# 12 features |
| Web Framework | ASP.NET Core Minimal API | 8.0 | Lightweight, fast startup, fewer allocations |
| Logging | Serilog + Console JSON | Latest | Structured logging, GCP-compatible JSON format |
| Validation | FluentValidation | 11.x | Explicit validation rules, testable |
| Testing | xUnit + FluentAssertions + Moq | Latest | Industry standard, expressive assertions |
| Integration Tests | Testcontainers | Latest | Real MongoDB + Pub/Sub emulator in tests |
| MongoDB Driver | MongoDB.Driver | 2.28.x | Latest stable with connection resilience |
| Pub/Sub Client | Google.Cloud.PubSub.V1 | Latest | Official GCP SDK |
| Observability | OpenTelemetry SDK | 1.9.x | Vendor-agnostic traces/metrics/logs |
| Container Base | mcr.microsoft.com/dotnet/aspnet:8.0-alpine | 8.0 | Minimal attack surface, small image size |

### 5. Configuration Strategy

**Environment Variables (12-factor app):**
```
ASPNETCORE_ENVIRONMENT=Production
MONGO_CONNECTION_STRING=<from Secret Manager>
MONGO_DATABASE=LoginRegistrations
GCP_PROJECT_ID=<your-project>
PUBSUB_TOPIC_LOGIN=login-registration-events
PUBSUB_SUBSCRIPTION_LOGIN=login-registration-processor
SERVICE_NAME=login-api-proceso-mensajes
SERVICE_VERSION=1.0.0
OTEL_EXPORTER_OTLP_ENDPOINT=<optional>
NEW_RELIC_LICENSE_KEY=<from Secret Manager>
```

**Secret Management:**
- Use Secret Manager for sensitive values (connection strings, API keys)
- Mount secrets as environment variables via Cloud Run/GKE configuration
- Never commit secrets to repository

### 6. Pub/Sub Integration Pattern

**Push Subscription (Chosen for Simplicity):**
```
[Login Event Producer] 
    → Pub/Sub Topic: "login-registration-events"
        → Push Subscription → Cloud Run: POST /api/v1/login-registrations/process
            → Validates payload
            → Calls Application Command Handler
            → Saves to MongoDB
            → Returns 200 (ack) or 4xx/5xx (nack for retry)
```

**Benefits:**
- No polling required
- Auto-scaling based on request rate
- Cloud Run handles concurrency
- Pub/Sub retries on non-2xx responses

### 7. Observability Strategy

**Structured Logging:**
- JSON format compatible with Cloud Logging
- Correlation ID on every log entry (from header or generated)
- Log levels: Information (business events), Warning (degraded), Error (failures)
- No PII in logs

**Traces:**
- OpenTelemetry instrumentation for HTTP and database calls
- Export to Cloud Trace or OTLP collector
- Distributed tracing across services

**Metrics:**
- Custom metrics: message processing rate, MongoDB latency, validation failures
- Export to Cloud Monitoring
- Alerts on error rates and latency percentiles

**Health Checks:**
- Liveness: `/health` - returns 200 if process is alive
- Readiness: `/ready` - checks MongoDB ping + Pub/Sub connectivity

### 8. Security & Compliance

- **Non-root user:** Container runs as UID 10001
- **Minimal base image:** Alpine Linux (smaller attack surface)
- **No secrets in image:** All secrets via env vars/Secret Manager
- **TLS in transit:** Cloud Run enforces HTTPS
- **IAM:** Service account with least-privilege permissions
- **Vulnerability scanning:** Trivy in CI/CD pipeline
- **Dockerfile linting:** Hadolint in CI/CD

### 9. CI/CD Pipeline

**GitHub Actions Workflow:**
1. **Build:** Restore → Build → Test (with coverage)
2. **Quality:** Linter, coverage threshold (≥80%)
3. **Docker:** Multi-stage build → Trivy scan
4. **Publish:** Push to Artifact Registry
5. **Deploy:** Deploy to Cloud Run (via `gcloud run deploy`)

**Deployment Environments:**
- Dev: Auto-deploy on push to `develop`
- QA: Auto-deploy on push to `main`
- Production: Manual approval + semantic version tag

### 10. Testing Strategy

| Test Type | Coverage Target | Tools | Purpose |
|-----------|----------------|-------|---------|
| Unit Tests | ≥80% (Application + Domain) | xUnit, Moq, FluentAssertions | Fast feedback, business logic validation |
| Integration Tests | Key paths | xUnit, Testcontainers | MongoDB + Pub/Sub emulator, end-to-end flows |
| Contract Tests | API endpoints | .http files | Manual/automated API validation |
| Load Tests (future) | N/A | k6, Locust | Performance validation |

## Consequences

### Positive
✅ **Modernized architecture** - Clean Architecture enables maintainability and testability  
✅ **Cloud-native** - Containers, health checks, structured logging, auto-scaling  
✅ **Cost optimization** - Cloud Run scales to zero, pay per request  
✅ **Improved observability** - Structured logs, traces, correlation IDs  
✅ **Better developer experience** - Local dev with docker-compose, fast feedback  
✅ **Security** - Non-root containers, secret management, vulnerability scanning  
✅ **CI/CD ready** - Automated testing, building, scanning, deployment  

### Negative
⚠️ **Learning curve** - Team needs to learn GCP services (Pub/Sub, Cloud Run, Secret Manager)  
⚠️ **Migration effort** - Refactoring to Clean Architecture requires time  
⚠️ **Operational changes** - New monitoring dashboards, alerting rules  

### Risks & Mitigations
| Risk | Mitigation |
|------|-----------|
| Message loss during migration | Use Pub/Sub message retention (7 days), parallel run Azure+GCP |
| Performance degradation | Load testing, gradual rollout, rollback plan |
| MongoDB connection exhaustion | Connection pooling, max pool size tuning, health checks |
| Pub/Sub push failures | Exponential backoff, dead-letter topics, alerting |

## Implementation Phases

**Phase 1: Foundation (Week 1)**
- Create Clean Architecture structure
- Migrate domain entities with validation
- Implement Application command handlers
- MongoDB repository with health checks

**Phase 2: API & Infrastructure (Week 2)**
- WebApi with Minimal API endpoints
- Pub/Sub publisher/subscriber adapters
- Correlation ID middleware
- Structured logging with Serilog

**Phase 3: Containerization (Week 3)**
- Dockerfiles (WebApi)
- docker-compose for local dev
- Health checks and graceful shutdown

**Phase 4: Testing (Week 4)**
- Unit tests (≥80% coverage)
- Integration tests with Testcontainers
- .http files for manual testing

**Phase 5: CI/CD & Deployment (Week 5)**
- GitHub Actions workflow
- Cloud Run deployment manifests
- GKE manifests (optional)
- Documentation

**Phase 6: Production Rollout (Week 6)**
- Deploy to QA, validate end-to-end
- Parallel run (Azure + GCP)
- Gradual traffic shift
- Decommission Azure Functions

## References

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Google Cloud Run Documentation](https://cloud.google.com/run/docs)
- [Google Cloud Pub/Sub Push Subscriptions](https://cloud.google.com/pubsub/docs/push)
- [.NET 8 Release Notes](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
- [OpenTelemetry .NET](https://opentelemetry.io/docs/languages/net/)



