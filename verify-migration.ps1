# Migration Verification Script
# Run this to verify the Azure -> GCP migration was successful

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  MIGRATION VERIFICATION SCRIPT" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$ErrorCount = 0
$SuccessCount = 0

# Function to test and report
function Test-Step {
    param(
        [string]$Name,
        [scriptblock]$Test,
        [string]$ExpectedResult
    )
    
    Write-Host "Testing: $Name..." -NoNewline
    
    try {
        $result = & $Test
        if ($result) {
            Write-Host " ✅ PASS" -ForegroundColor Green
            Write-Host "  → $ExpectedResult" -ForegroundColor Gray
            $script:SuccessCount++
            return $true
        } else {
            Write-Host " ❌ FAIL" -ForegroundColor Red
            $script:ErrorCount++
            return $false
        }
    }
    catch {
        Write-Host " ❌ ERROR" -ForegroundColor Red
        Write-Host "  → $_" -ForegroundColor Red
        $script:ErrorCount++
        return $false
    }
}

Write-Host "1. SOLUTION BUILD VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "Solution builds successfully" -Test {
    $output = dotnet build LoginApiProcesoMensajes.sln --configuration Release --verbosity quiet 2>&1
    $LASTEXITCODE -eq 0
} -ExpectedResult "Solution compiles with 0 errors"

Write-Host ""
Write-Host "2. UNIT TESTS VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "Unit tests pass" -Test {
    $output = dotnet test tests/UnitTests/UnitTests.csproj --verbosity quiet --no-build 2>&1
    $LASTEXITCODE -eq 0
} -ExpectedResult "All unit tests pass"

Write-Host ""
Write-Host "3. DOCKER SERVICES VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Write-Host "Starting Docker services..." -ForegroundColor Cyan
docker-compose -f docker-compose.dev.yml up -d --build 2>&1 | Out-Null
Start-Sleep -Seconds 20

Test-Step -Name "MongoDB container is running" -Test {
    $containers = docker ps --filter "name=login-mongodb" --format "{{.Names}}"
    $containers -match "login-mongodb"
} -ExpectedResult "MongoDB container is healthy"

Test-Step -Name "WebApi container is running" -Test {
    $containers = docker ps --filter "name=login-webapi" --format "{{.Names}}"
    $containers -match "login-webapi"
} -ExpectedResult "WebApi container is healthy"

Write-Host ""
Write-Host "4. API ENDPOINTS VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "Health endpoint responds" -Test {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:8080/health" -UseBasicParsing -TimeoutSec 5
        $response.StatusCode -eq 200
    } catch {
        $false
    }
} -ExpectedResult "Returns 200 OK"

Test-Step -Name "Readiness endpoint responds" -Test {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:8080/ready" -UseBasicParsing -TimeoutSec 5
        $response.StatusCode -eq 200
    } catch {
        $false
    }
} -ExpectedResult "MongoDB and Pub/Sub checks pass"

Test-Step -Name "Swagger UI is accessible" -Test {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:8080" -UseBasicParsing -TimeoutSec 5
        $response.StatusCode -eq 200 -and $response.Content -match "swagger"
    } catch {
        $false
    }
} -ExpectedResult "Swagger UI loads"

Write-Host ""
Write-Host "5. FUNCTIONAL VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "Can submit valid login registration" -Test {
    try {
        $body = @{
            email = "verification.test@example.com"
            idAplicacion = "VERIFY_APP"
            exito = $true
            glosa = "Verification test"
            ip = "192.168.1.100"
            fecha = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ssZ")
        } | ConvertTo-Json

        $headers = @{
            "Content-Type" = "application/json"
            "X-Correlation-Id" = "verify-$(Get-Date -Format 'yyyyMMddHHmmss')"
        }

        $response = Invoke-WebRequest -Uri "http://localhost:8080/api/v1/login-registrations/submit" `
            -Method POST `
            -Body $body `
            -Headers $headers `
            -UseBasicParsing `
            -TimeoutSec 5

        $response.StatusCode -eq 200
    } catch {
        $false
    }
} -ExpectedResult "Login registration saved successfully"

Test-Step -Name "Validates invalid email format" -Test {
    try {
        $body = @{
            email = "invalid-email"
            idAplicacion = "APP001"
            exito = $true
            glosa = "Test"
            ip = "192.168.1.1"
            fecha = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ssZ")
        } | ConvertTo-Json

        $headers = @{
            "Content-Type" = "application/json"
        }

        $response = Invoke-WebRequest -Uri "http://localhost:8080/api/v1/login-registrations/submit" `
            -Method POST `
            -Body $body `
            -Headers $headers `
            -UseBasicParsing `
            -TimeoutSec 5

        $false # Should not reach here
    } catch {
        $_.Exception.Response.StatusCode.value__ -eq 400
    }
} -ExpectedResult "Returns 400 Bad Request for invalid data"

Write-Host ""
Write-Host "6. DATA PERSISTENCE VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "Data persisted to MongoDB" -Test {
    $result = docker exec login-mongodb mongosh --quiet --eval "db.getSiblingDB('LoginRegistrationsDev').RegistroLogins.countDocuments()"
    $count = [int]$result
    $count -gt 0
} -ExpectedResult "At least one record exists in MongoDB"

Write-Host ""
Write-Host "7. LOGGING VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "Structured logs are generated" -Test {
    $logs = docker-compose -f docker-compose.dev.yml logs webapi 2>&1
    $logs -match "CorrelationId" -and $logs -match "Login registration saved successfully"
} -ExpectedResult "Logs contain structured data with correlation IDs"

Write-Host ""
Write-Host "8. ARCHITECTURE VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "Domain layer exists" -Test {
    Test-Path "src/Domain/Domain.csproj"
} -ExpectedResult "Domain project found"

Test-Step -Name "Application layer exists" -Test {
    Test-Path "src/Application/Application.csproj"
} -ExpectedResult "Application project found"

Test-Step -Name "Infrastructure layer exists" -Test {
    Test-Path "src/Infrastructure/Infrastructure.csproj"
} -ExpectedResult "Infrastructure project found"

Test-Step -Name "WebApi layer exists" -Test {
    Test-Path "src/WebApi/WebApi.csproj"
} -ExpectedResult "WebApi project found"

Test-Step -Name "Unit tests exist" -Test {
    Test-Path "tests/UnitTests/UnitTests.csproj"
} -ExpectedResult "Unit tests project found"

Test-Step -Name "Integration tests exist" -Test {
    Test-Path "tests/IntegrationTests/IntegrationTests.csproj"
} -ExpectedResult "Integration tests project found"

Write-Host ""
Write-Host "9. DOCUMENTATION VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "README exists" -Test {
    Test-Path "README.md"
} -ExpectedResult "README.md found"

Test-Step -Name "Migration summary exists" -Test {
    Test-Path "MIGRATION_SUMMARY.md"
} -ExpectedResult "MIGRATION_SUMMARY.md found"

Test-Step -Name "ADR exists" -Test {
    Test-Path "docs/ADR/0001-migracion-azure-gcp.md"
} -ExpectedResult "Architecture Decision Record found"

Test-Step -Name "HTTP test files exist" -Test {
    Test-Path "http/login-registration.http"
} -ExpectedResult "HTTP test collection found"

Write-Host ""
Write-Host "10. CI/CD VERIFICATION" -ForegroundColor Yellow
Write-Host "================================" -ForegroundColor Yellow

Test-Step -Name "GitHub Actions workflow exists" -Test {
    Test-Path ".github/workflows/ci.yml"
} -ExpectedResult "CI/CD pipeline configured"

Test-Step -Name "Dockerfile exists" -Test {
    Test-Path "Dockerfile"
} -ExpectedResult "Dockerfile found"

Test-Step -Name "Docker Compose exists" -Test {
    Test-Path "docker-compose.dev.yml"
} -ExpectedResult "Docker Compose configuration found"

Test-Step -Name "Cloud Run manifests exist" -Test {
    (Test-Path "infra/cloudrun/webapi-qa.yaml") -and (Test-Path "infra/cloudrun/webapi-prod.yaml")
} -ExpectedResult "Cloud Run deployment manifests found"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  VERIFICATION SUMMARY" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Total Tests: $($SuccessCount + $ErrorCount)" -ForegroundColor White
Write-Host "Passed: $SuccessCount" -ForegroundColor Green
Write-Host "Failed: $ErrorCount" -ForegroundColor Red
Write-Host ""

if ($ErrorCount -eq 0) {
    Write-Host "✅ MIGRATION VERIFICATION SUCCESSFUL!" -ForegroundColor Green
    Write-Host "All checks passed. The migration is complete and functional." -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Review the comprehensive documentation in README.md" -ForegroundColor White
    Write-Host "2. Check MIGRATION_SUMMARY.md for deployment details" -ForegroundColor White
    Write-Host "3. Deploy to GCP Cloud Run following the guide" -ForegroundColor White
    Write-Host "4. Configure Pub/Sub topics and subscriptions" -ForegroundColor White
    Write-Host ""
    exit 0
} else {
    Write-Host "⚠️  SOME CHECKS FAILED" -ForegroundColor Yellow
    Write-Host "Please review the failed checks above." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Common issues:" -ForegroundColor Cyan
    Write-Host "- Docker Desktop not running" -ForegroundColor White
    Write-Host "- Port 8080 already in use" -ForegroundColor White
    Write-Host "- Services need more time to start (wait and retry)" -ForegroundColor White
    Write-Host ""
    exit 1
}

# Cleanup message
Write-Host "To stop services: docker-compose -f docker-compose.dev.yml down" -ForegroundColor Gray







