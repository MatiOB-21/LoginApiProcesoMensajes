# Login API Proceso Mensajes

> **Microservice for processing login registration events on Google Cloud Platform**

Migrated from Azure Functions to GCP Cloud Run, following Clean Architecture principles with production-grade containerization, observability, and CI/CD.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Service Mapping](#service-mapping)
- [Prerequisites](#prerequisites)
- [Quick Start](#quick-start)
- [Configuration](#configuration)
- [Development](#development)
- [Testing](#testing)
- [Deployment](#deployment)
- [Observability](#observability)
- [API Documentation](#api-documentation)
- [Contributing](#contributing)

---

## 🎯 Overview

This microservice processes login registration events from Google Cloud Pub/Sub and persists them to MongoDB. It provides:

- **Clean Architecture**: Domain, Application, Infrastructure, and WebApi layers
- **Event-Driven**: Pub/Sub push subscription handler
- **Health Checks**: Liveness (`/health`) and readiness (`/ready`) probes
- **Structured Logging**: JSON logs with correlation IDs
- **OpenTelemetry**: Distributed tracing and metrics
- **Containerized**: Multi-stage Docker builds with security best practices
- **CI/CD**: GitHub Actions pipeline with testing, scanning, and deployment

### Key Features

✅ Processes login registration events  
✅ Stores data in MongoDB with validation  
✅ Pub/Sub push endpoint for event consumption  
✅ RESTful API for direct submission (testing)  
✅ Correlation ID propagation for traceability  
✅ Health checks for Kubernetes/Cloud Run  
✅ Production-grade error handling (RFC 7807)  
✅ Unit & integration tests (≥80% coverage)  

---

## 🏗️ Architecture

### Clean Architecture Layers

```
┌─────────────────────────────────────────────────────────┐
│                       WebApi                            │
│  - HTTP Endpoints (Minimal API)                        │
│  - Pub/Sub Push Handler                                │
│  - Middleware (Correlation, Exception)                 │
│  - Health Checks                                        │
└────────────────────┬────────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────────┐
│                   Application                           │
│  - Command Handlers (CQRS)                             │
│  - Validators (FluentValidation)                       │
│  - Interfaces (Ports)                                   │
└────────────────────┬────────────────────────────────────┘
                     │
        ┌────────────┴────────────┐
        │                         │
┌───────▼──────┐         ┌────────▼─────────┐
│   Domain     │         │  Infrastructure  │
│              │         │                  │
│ - Entities   │◄────────┤ - Repositories   │
│ - Validation │         │ - MongoDB        │
│ - Exceptions │         │ - Pub/Sub        │
│              │         │ - HealthChecks   │
└──────────────┘         └──────────────────┘
```

### Technology Stack

| Component | Technology | Version |
|-----------|-----------|---------|
| Runtime | .NET | 8.0 |
| Framework | ASP.NET Core Minimal API | 8.0 |
| Database | MongoDB | 7.0 |
| Messaging | Google Cloud Pub/Sub | - |
| Logging | Serilog | 8.x |
| Validation | FluentValidation | 11.x |
| Testing | xUnit, Moq, FluentAssertions | Latest |
| Containerization | Docker | - |
| Orchestration | Cloud Run / GKE | - |
| CI/CD | GitHub Actions | - |
| Observability | OpenTelemetry | 1.9.x |

---

## 🔄 Service Mapping

### Azure → GCP Migration

| Azure Service | GCP Service | Implementation |
|--------------|-------------|----------------|
| Azure Functions (Service Bus Trigger) | **Cloud Run + Pub/Sub Push** | HTTP endpoint receives push messages |
| Azure Service Bus | **Google Cloud Pub/Sub** | Topic + Push Subscription |
| Application Insights | **Cloud Logging + Monitoring + Trace** | Structured logs + OpenTelemetry |
| Azure Key Vault | **Secret Manager** | Secrets mounted as env vars |
| Timer Trigger (future) | **Cloud Scheduler → Pub/Sub** | Cron jobs publish to topics |

### Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/health` | Liveness probe (returns 200 if running) |
| GET | `/ready` | Readiness probe (checks MongoDB + Pub/Sub) |
| GET | `/health/detailed` | Detailed health status with dependencies |
| POST | `/api/v1/login-registrations/process` | Pub/Sub push endpoint (production) |
| POST | `/api/v1/login-registrations/submit` | Direct submission (testing) |
| GET | `/` | Swagger UI |

---

## 📦 Prerequisites

### Local Development

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Docker Compose](https://docs.docker.com/compose/install/)
- [MongoDB](https://www.mongodb.com/try/download/community) (or use Docker)
- [Make](https://www.gnu.org/software/make/) (optional, for Makefile commands)

### GCP Deployment

- [Google Cloud SDK](https://cloud.google.com/sdk/docs/install)
- GCP Project with billing enabled
- Service Account with permissions:
  - Cloud Run Admin
  - Artifact Registry Writer
  - Secret Manager Secret Accessor
  - Pub/Sub Publisher/Subscriber

---

## 🚀 Quick Start

### 1. Clone Repository

```bash
cd ~/development
git clone <repository-url> LoginApiProcesoMensajes
cd LoginApiProcesoMensajes
```

### 2. Local Development (Docker Compose)

```bash
# Start MongoDB and WebApi
make docker-compose-up

# View logs
make docker-compose-logs

# Test health endpoint
curl http://localhost:8080/health

# Stop services
make docker-compose-down
```

### 3. Run Locally (without Docker)

```bash
# Start MongoDB (if not running)
docker run -d -p 27017:27017 --name mongo mongo:7.0

# Restore and build
make build

# Run the API
make run

# Or directly with dotnet
dotnet run --project src/WebApi/WebApi.csproj
```

### 4. Run Tests

```bash
# Run all tests
make test

# Run tests with coverage
make test-coverage
```

---

## ⚙️ Configuration

### Environment Variables

Copy `env.example` to `.env` (for local development):

```bash
cp env.example .env
```

| Variable | Description | Example |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Development`, `QA`, `Production` |
| `ASPNETCORE_URLS` | Listening URLs | `http://+:8080` |
| `ServiceName` | Service identifier | `login-api-proceso-mensajes` |
| `ServiceVersion` | Service version | `1.0.0` |
| `MongoDB__ConnectionString` | MongoDB connection string | `mongodb://localhost:27017` |
| `MongoDB__DatabaseName` | Database name | `LoginRegistrationsDev` |
| `PubSub__ProjectId` | GCP Project ID | `my-gcp-project` |
| `PubSub__TopicId` | Pub/Sub topic | `login-registration-events` |
| `PubSub__SubscriptionId` | Pub/Sub subscription | `login-registration-processor` |
| `GCP_PROJECT_ID` | GCP Project ID | `my-gcp-project` |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | OpenTelemetry endpoint (optional) | `http://localhost:4317` |

### Configuration Files

- `src/WebApi/appsettings.json` - Base configuration (no secrets)
- `src/WebApi/appsettings.Development.json` - Development overrides
- `env.example` - Environment variables template

### Secret Management (Production)

Store secrets in GCP Secret Manager:

```bash
# Create secrets
echo -n "mongodb://user:pass@host:27017" | gcloud secrets create mongo-connection-string --data-file=-
echo -n "my-gcp-project-id" | gcloud secrets create gcp-project-id --data-file=-

# Grant access to service account
gcloud secrets add-iam-policy-binding mongo-connection-string \
  --member="serviceAccount:login-api-sa@PROJECT_ID.iam.gserviceaccount.com" \
  --role="roles/secretmanager.secretAccessor"
```

---

## 🛠️ Development

### Project Structure

```
LoginApiProcesoMensajes/
├── src/
│   ├── Domain/                 # Domain entities, value objects, exceptions
│   ├── Application/            # Use cases, command handlers, interfaces
│   ├── Infrastructure/         # MongoDB, Pub/Sub, health checks
│   ├── WebApi/                 # HTTP API, endpoints, middleware
│   └── BuildingBlocks/         # Shared abstractions
├── tests/
│   ├── UnitTests/              # Unit tests (Domain + Application)
│   └── IntegrationTests/       # Integration tests (MongoDB, Pub/Sub)
├── infra/
│   ├── cloudrun/               # Cloud Run manifests
│   └── k8s/                    # Kubernetes manifests (GKE)
├── docs/
│   └── ADR/                    # Architecture Decision Records
├── http/                       # HTTP test files (.http)
├── .github/workflows/          # GitHub Actions CI/CD
├── Dockerfile                  # Multi-stage Docker build
├── docker-compose.dev.yml      # Local development environment
├── Makefile                    # Common commands
└── README.md
```

### Common Commands (Makefile)

```bash
make help              # Show all available commands
make restore           # Restore NuGet packages
make build             # Build solution
make test              # Run all tests
make test-coverage     # Run tests with coverage
make run               # Run WebApi locally
make docker-build      # Build Docker image
make docker-run        # Run Docker container
make docker-compose-up # Start all services with compose
make clean             # Clean build artifacts
```

### Adding New Features

1. **Domain Entity**: Add to `src/Domain/Entities/`
2. **Command**: Create in `src/Application/Commands/`
3. **Validator**: Add FluentValidation validator
4. **Handler**: Implement handler in `src/Application/Handlers/`
5. **Repository**: Add interface in Application, implement in Infrastructure
6. **Endpoint**: Map in `src/WebApi/Endpoints/`
7. **Tests**: Add unit tests (≥80% coverage)

---

## 🧪 Testing

### Unit Tests

Located in `tests/UnitTests/`. Tests Domain and Application layers with mocks.

```bash
# Run unit tests
dotnet test tests/UnitTests/UnitTests.csproj --verbosity normal

# With coverage
dotnet test tests/UnitTests/UnitTests.csproj --collect:"XPlat Code Coverage"
```

### Integration Tests

Located in `tests/IntegrationTests/`. Uses Testcontainers for MongoDB.

```bash
# Run integration tests (requires Docker)
dotnet test tests/IntegrationTests/IntegrationTests.csproj --verbosity normal
```

### Manual Testing

Use the `.http` files in the `http/` directory with VS Code REST Client or JetBrains HTTP client:

```bash
# Open in VS Code
code http/login-registration.http
```

### Coverage Target

- **Minimum**: 80% code coverage for Application and Domain layers
- **Measured in CI**: GitHub Actions workflow runs coverage and uploads to Codecov

---

## 🚢 Deployment

### Docker Build

```bash
# Build image
docker build -t login-api-proceso-mensajes:latest .

# Run container
docker run -p 8080:8080 \
  -e MongoDB__ConnectionString=mongodb://mongo:27017 \
  -e MongoDB__DatabaseName=LoginRegistrations \
  login-api-proceso-mensajes:latest
```

### Deploy to GCP Cloud Run (Manual)

#### 1. Build and Push Image

```bash
export PROJECT_ID=your-gcp-project-id

# Build and push to Artifact Registry
gcloud builds submit --tag us-central1-docker.pkg.dev/$PROJECT_ID/docker/login-api-proceso-mensajes:latest
```

#### 2. Deploy to Cloud Run (QA)

```bash
gcloud run deploy login-api-proceso-mensajes-qa \
  --image us-central1-docker.pkg.dev/$PROJECT_ID/docker/login-api-proceso-mensajes:latest \
  --region us-central1 \
  --platform managed \
  --allow-unauthenticated \
  --min-instances 0 \
  --max-instances 10 \
  --memory 512Mi \
  --cpu 1 \
  --set-env-vars="ASPNETCORE_ENVIRONMENT=QA,ServiceName=login-api-proceso-mensajes" \
  --set-secrets="MongoDB__ConnectionString=mongo-connection-string:latest,GCP_PROJECT_ID=gcp-project-id:latest"
```

#### 3. Deploy to Cloud Run (Production)

```bash
gcloud run deploy login-api-proceso-mensajes-prod \
  --image us-central1-docker.pkg.dev/$PROJECT_ID/docker/login-api-proceso-mensajes:latest \
  --region us-central1 \
  --platform managed \
  --allow-unauthenticated \
  --min-instances 1 \
  --max-instances 50 \
  --memory 1Gi \
  --cpu 2 \
  --set-env-vars="ASPNETCORE_ENVIRONMENT=Production,ServiceName=login-api-proceso-mensajes" \
  --set-secrets="MongoDB__ConnectionString=mongo-connection-string:latest,GCP_PROJECT_ID=gcp-project-id:latest"
```

### Using Makefile

```bash
# Build and push to Artifact Registry
make gcp-build

# Deploy to QA
make gcp-deploy-qa

# Deploy to Production
make gcp-deploy-prod
```

### CI/CD (GitHub Actions)

The `.github/workflows/ci.yml` pipeline:

1. **Build & Test**: Restores, builds, runs tests with coverage
2. **Docker Build**: Builds image, runs Trivy scan, lints Dockerfile
3. **Publish Image**: Pushes to Artifact Registry (on push to `main`/`develop`)
4. **Deploy QA**: Auto-deploys to Cloud Run QA (on push to `develop`)
5. **Deploy Prod**: Auto-deploys to Cloud Run Production (on push to `main`)

**Required GitHub Secrets:**
- `GCP_PROJECT_ID`: Your GCP project ID
- `GCP_SA_KEY`: Service account JSON key with deployment permissions

### Pub/Sub Configuration

#### 1. Create Topic

```bash
gcloud pubsub topics create login-registration-events
```

#### 2. Create Push Subscription

```bash
export CLOUD_RUN_URL=$(gcloud run services describe login-api-proceso-mensajes-prod --region us-central1 --format='value(status.url)')

gcloud pubsub subscriptions create login-registration-processor \
  --topic=login-registration-events \
  --push-endpoint=$CLOUD_RUN_URL/api/v1/login-registrations/process \
  --ack-deadline=60 \
  --message-retention-duration=7d
```

#### 3. Publish Test Message

```bash
gcloud pubsub topics publish login-registration-events \
  --message='{"email":"test@example.com","idAplicacion":"APP001","exito":true,"glosa":"Test","ip":"192.168.1.1","fecha":"2025-10-13T12:00:00Z"}'
```

---

## 📊 Observability

### Structured Logging

- **Format**: JSON (compact format for GCP)
- **Correlation ID**: Propagated from `X-Correlation-Id` header (or generated)
- **Log Levels**: Debug (dev), Information (prod), Warning, Error

**Example Log Entry:**

```json
{
  "@t": "2025-10-13T12:00:00.000Z",
  "@mt": "Login registration saved successfully",
  "CorrelationId": "abc-123",
  "Email": "user@example.com",
  "ServiceName": "login-api-proceso-mensajes",
  "Environment": "Production"
}
```

### Distributed Tracing

- **OpenTelemetry SDK** instruments HTTP and database calls
- Export to **Cloud Trace** or OTLP endpoint
- Set `OTEL_EXPORTER_OTLP_ENDPOINT` for custom exporters

### Metrics

- **Custom Metrics**: Message processing rate, validation failures
- **Built-in**: HTTP request duration, database latency
- Export to **Cloud Monitoring**

### Health Checks

- **Liveness** (`/health`): Returns 200 if process is alive
- **Readiness** (`/ready`): Checks MongoDB + Pub/Sub connectivity
- Used by Cloud Run and GKE for traffic routing

---

## 📖 API Documentation

### Swagger UI

Access interactive API documentation at:

```
http://localhost:8080/
```

Or in production:

```
https://your-cloud-run-url.a.run.app/
```

### OpenAPI Spec

```
http://localhost:8080/swagger/v1/swagger.json
```

---

## 🤝 Contributing

### Development Workflow

1. Create feature branch from `develop`
2. Make changes following Clean Architecture principles
3. Add/update tests (maintain ≥80% coverage)
4. Run `make test` and `make docker-build` locally
5. Push and create Pull Request to `develop`
6. CI pipeline runs tests, linting, and security scans
7. Merge after approval (squash commits)

### Coding Standards

- Follow [C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use `dotnet format` for consistent formatting
- Write meaningful commit messages (Conventional Commits)
- Add XML documentation comments for public APIs
- Keep methods small (SRP) and testable

### ADRs

Document significant architectural decisions in `docs/ADR/`:

- Format: `NNNN-decision-title.md`
- Use template from [Michael Nygard's ADR format](https://github.com/joelparkerhenderson/architecture-decision-record)

---

## 📝 License

[Specify your license here]

---

## 📞 Support

For issues, questions, or contributions:

- **Issues**: [GitHub Issues](https://github.com/your-org/LoginApiProcesoMensajes/issues)
- **Docs**: [ADR 0001 - Migration Guide](docs/ADR/0001-migracion-azure-gcp.md)

---

**Built with ❤️ using .NET 8, Clean Architecture, and Google Cloud Platform**
