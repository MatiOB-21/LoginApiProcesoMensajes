# ✅ Guía de Verificación Manual de la Migración

## Pre-requisitos
- [ ] .NET 8.0 SDK instalado
- [ ] Docker Desktop instalado y corriendo (opcional para tests completos)

---

## 1️⃣ Verificación de Código y Compilación

### A. Compilación Sin Errores
```powershell
dotnet build LoginApiProcesoMensajes.sln -c Release
```
**Esperado:** 
```
Compilación realizado correctamente
```
- [ ] 0 errores de compilación
- [ ] Todos los proyectos compilan correctamente

---

## 2️⃣ Verificación de Tests

### B. Unit Tests (Sin Docker)
```powershell
dotnet test tests/UnitTests/UnitTests.csproj -c Release --no-build
```
**Esperado:**
```
Resumen de pruebas: total: 49; con errores: 0; correcto: 49
```
- [ ] Todos los unit tests pasan
- [ ] 0 tests fallando

### C. Integration Tests (Con Docker)
```powershell
# Primero iniciar Docker Desktop
docker-compose -f docker-compose.dev.yml up -d

# Esperar 20 segundos para que MongoDB inicie

# Ejecutar integration tests
dotnet test tests/IntegrationTests/IntegrationTests.csproj
```
**Esperado:**
- [ ] 4 integration tests ejecutan correctamente
- [ ] Tests de MongoDB funcionan

---

## 3️⃣ Verificación de Cobertura de Código

### D. Cobertura ≥ 80%
```powershell
dotnet test LoginApiProcesoMensajes.sln --collect:"XPlat Code Coverage" --settings coverlet.runsettings
```

**Verificar en la salida:**
```
line-rate="0.9869" (98.69%)
```
- [ ] Cobertura de línea ≥ 80%
- [ ] Cobertura de rama ≥ 80%

---

## 4️⃣ Verificación de Arquitectura

### E. Estructura de Capas (Clean Architecture)
```powershell
# Verificar que existen las carpetas correctas
ls src/
```

**Esperado:**
- [ ] `src/Domain` - Entidades y lógica de dominio
- [ ] `src/Application` - Casos de uso y comandos
- [ ] `src/Infrastructure` - Acceso a datos (MongoDB)
- [ ] `src/WebApi` - API REST y endpoints
- [ ] `src/BuildingBlocks` - Componentes compartidos

### F. Verificar Tests
```powershell
ls tests/
```
- [ ] `tests/UnitTests` - Tests unitarios
- [ ] `tests/IntegrationTests` - Tests de integración

---

## 5️⃣ Verificación de Funcionalidad (Con Docker)

### G. Iniciar Servicios
```powershell
docker-compose -f docker-compose.dev.yml up -d
```

**Verificar contenedores:**
```powershell
docker ps
```
- [ ] Contenedor `login-mongodb` corriendo
- [ ] Contenedor `login-webapi` corriendo

### H. Health Checks
```powershell
# Health endpoint
curl http://localhost:8080/health

# Readiness endpoint
curl http://localhost:8080/ready
```
- [ ] Health retorna 200 OK
- [ ] Ready retorna 200 OK
- [ ] MongoDB está conectado

### I. Swagger UI
Abrir en navegador:
```
http://localhost:8080
```
- [ ] Swagger UI carga correctamente
- [ ] Se ven los endpoints disponibles
- [ ] Endpoint `/api/v1/login-registrations/submit` está documentado

### J. Test Funcional - Crear Registro
```powershell
# Crear un registro válido
curl -X POST http://localhost:8080/api/v1/login-registrations/submit `
  -H "Content-Type: application/json" `
  -H "X-Correlation-Id: test-123" `
  -d '{
    "email": "test@example.com",
    "idAplicacion": "APP001",
    "exito": true,
    "glosa": "Test de verificación",
    "ip": "192.168.1.1",
    "fecha": "2025-01-13T10:00:00Z"
  }'
```
- [ ] Retorna 200 OK
- [ ] Respuesta indica éxito

### K. Test Validación - Email Inválido
```powershell
curl -X POST http://localhost:8080/api/v1/login-registrations/submit `
  -H "Content-Type: application/json" `
  -d '{
    "email": "email-invalido",
    "idAplicacion": "APP001",
    "exito": true,
    "glosa": "Test",
    "ip": "192.168.1.1",
    "fecha": "2025-01-13T10:00:00Z"
  }'
```
- [ ] Retorna 400 Bad Request
- [ ] Mensaje de error indica email inválido

---

## 6️⃣ Verificación de Persistencia

### L. Verificar Datos en MongoDB
```powershell
# Conectarse a MongoDB
docker exec -it login-mongodb mongosh

# En la consola de mongosh:
use LoginRegistrationsDev
db.RegistroLogins.find().pretty()
```
- [ ] Base de datos existe
- [ ] Colección `RegistroLogins` existe
- [ ] Registros se guardaron correctamente

---

## 7️⃣ Verificación de Logs

### M. Logs Estructurados
```powershell
docker-compose -f docker-compose.dev.yml logs webapi
```

**Buscar en los logs:**
- [ ] `"CorrelationId"` presente en logs
- [ ] `"Login registration saved successfully"` aparece
- [ ] Logs en formato JSON estructurado
- [ ] Timestamps correctos

---

## 8️⃣ Verificación de Documentación

### N. Documentos Clave
- [ ] `README.md` - Descripción del proyecto
- [ ] `MIGRATION_SUMMARY.md` - Resumen de migración
- [ ] `QUICKSTART.md` - Guía rápida
- [ ] `docs/ADR/0001-migracion-azure-gcp.md` - Decisiones arquitectónicas
- [ ] `ACCEPTANCE_CRITERIA_VERIFICATION.md` - Verificación de criterios
- [ ] `http/login-registration.http` - Tests HTTP

---

## 9️⃣ Verificación de CI/CD

### O. Archivos de Despliegue
- [ ] `Dockerfile` - Imagen Docker
- [ ] `docker-compose.dev.yml` - Entorno local
- [ ] `.github/workflows/ci.yml` - Pipeline CI/CD
- [ ] `infra/cloudrun/webapi-qa.yaml` - Cloud Run QA
- [ ] `infra/cloudrun/webapi-prod.yaml` - Cloud Run Prod

---

## 🔟 Verificación de Migración Azure → GCP

### P. Cambios Realizados
- [ ] ✅ Azure Service Bus → **Google Cloud Pub/Sub**
- [ ] ✅ Azure Cosmos DB (SQL API) → **MongoDB**
- [ ] ✅ Azure Functions → **WebApi + Cloud Run**
- [ ] ✅ Arquitectura monolítica → **Clean Architecture**
- [ ] ✅ Sin tests → **49 unit tests + 4 integration tests**
- [ ] ✅ Sin cobertura → **98.69% cobertura**

---

## ✅ Checklist Final

### Criterios de Aceptación Cumplidos
- [ ] ✅ **0 errores de compilación**
- [ ] ✅ **Tests en verde** (49 pasando)
- [ ] ✅ **Cobertura ≥ 80%** (98.69% actual)

### Funcionalidad Verificada
- [ ] API REST funciona correctamente
- [ ] Validaciones funcionan
- [ ] Datos se persisten en MongoDB
- [ ] Health checks funcionan
- [ ] Logs estructurados funcionan

### Arquitectura Verificada
- [ ] Clean Architecture implementada
- [ ] Capas correctamente separadas
- [ ] Dependency injection configurada
- [ ] Unit tests completos
- [ ] Integration tests funcionales

---

## 🚀 Próximos Pasos

1. **Desplegar a GCP:**
   ```bash
   gcloud run deploy login-webapi \
     --source . \
     --region us-central1 \
     --platform managed
   ```

2. **Configurar Pub/Sub:**
   - Crear topic de Pub/Sub
   - Configurar suscripciones
   - Actualizar variables de entorno

3. **Monitoreo:**
   - Configurar Cloud Logging
   - Configurar Cloud Monitoring
   - Alertas y dashboards

---

## 🛑 Limpieza

Para detener los servicios:
```powershell
docker-compose -f docker-compose.dev.yml down
```

Para limpiar volúmenes:
```powershell
docker-compose -f docker-compose.dev.yml down -v
```




