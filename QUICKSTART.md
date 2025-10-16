# 🚀 Quick Start Guide

Get the Login API up and running in 5 minutes.

---

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop) installed and running
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (optional, for local development without Docker)

---

## ⚡ 1-Minute Start (Docker Compose)

```bash
# Clone the repository (if not already cloned)
cd ~/development/LoginApiProcesoMensajes

# Start MongoDB and API
docker-compose -f docker-compose.dev.yml up -d

# Wait ~10 seconds for services to start

# Test the API
curl http://localhost:8080/health

# Expected output:
# {"status":"Healthy","timestamp":"2025-10-13T12:00:00.000Z"}
```

**Access Swagger UI**: Open http://localhost:8080 in your browser

**View Logs**:
```bash
docker-compose -f docker-compose.dev.yml logs -f webapi
```

**Stop Services**:
```bash
docker-compose -f docker-compose.dev.yml down
```

---

## 🧪 Quick Test

### 1. Submit a Login Registration

```bash
curl -X POST http://localhost:8080/api/v1/login-registrations/submit \
  -H "Content-Type: application/json" \
  -H "X-Correlation-Id: test-123" \
  -d '{
    "email": "user@example.com",
    "idAplicacion": "APP001",
    "exito": true,
    "glosa": "Login successful",
    "ip": "192.168.1.100",
    "fecha": "2025-10-13T12:00:00Z"
  }'
```

**Expected Response**:
```json
{"message":"Login registration saved successfully"}
```

### 2. Check Health

```bash
# Liveness
curl http://localhost:8080/health

# Readiness (checks MongoDB + Pub/Sub)
curl http://localhost:8080/ready

# Detailed health
curl http://localhost:8080/health/detailed
```

---

## 🛠️ Alternative: Run Without Docker

### 1. Start MongoDB

```bash
docker run -d -p 27017:27017 --name mongo mongo:7.0
```

### 2. Run the API

```bash
cd ~/development/LoginApiProcesoMensajes

# Build
dotnet build LoginApiProcesoMensajes.sln

# Run
dotnet run --project src/WebApi/WebApi.csproj
```

### 3. Test

```bash
curl http://localhost:8080/health
```

---

## 📝 Using HTTP Files (VS Code / JetBrains)

1. Open `http/login-registration.http` in VS Code or JetBrains IDE
2. Click "Send Request" on any endpoint
3. View response inline

---

## 🧪 Run Tests

```bash
# All tests
dotnet test LoginApiProcesoMensajes.sln

# Unit tests only
dotnet test tests/UnitTests/UnitTests.csproj

# Integration tests only (requires Docker)
dotnet test tests/IntegrationTests/IntegrationTests.csproj
```

---

## 🐳 Build Docker Image

```bash
# Build
docker build -t login-api:local .

# Run
docker run -p 8080:8080 \
  -e MongoDB__ConnectionString=mongodb://host.docker.internal:27017 \
  -e MongoDB__DatabaseName=LoginRegistrationsDev \
  login-api:local
```

---

## 📚 Next Steps

- Read the full [README.md](README.md) for detailed documentation
- Review [MIGRATION_SUMMARY.md](MIGRATION_SUMMARY.md) for migration details
- Check [docs/ADR/0001-migracion-azure-gcp.md](docs/ADR/0001-migracion-azure-gcp.md) for architecture decisions
- Explore deployment to GCP Cloud Run in the README

---

## 🆘 Troubleshooting

### MongoDB connection error

```bash
# Check MongoDB is running
docker ps | grep mongo

# Restart MongoDB
docker restart mongo
```

### Port 8080 already in use

```bash
# Find process using port 8080
# Windows
netstat -ano | findstr :8080

# macOS/Linux
lsof -i :8080

# Kill the process or use a different port
export ASPNETCORE_URLS=http://+:5000
dotnet run --project src/WebApi/WebApi.csproj
```

### Docker build fails

```bash
# Clean Docker cache
docker system prune -a

# Rebuild
docker-compose -f docker-compose.dev.yml up --build
```

---

**You're all set! 🎉**

For more details, see the [README.md](README.md).








