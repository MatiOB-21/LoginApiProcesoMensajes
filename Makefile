.PHONY: help build test run docker-build docker-run docker-compose-up docker-compose-down clean restore lint

# Variables
DOCKER_IMAGE_NAME = login-api-proceso-mensajes
DOCKER_TAG = latest
SOLUTION = src/WebApi/WebApi.csproj
TEST_UNIT = tests/UnitTests/UnitTests.csproj
TEST_INTEGRATION = tests/IntegrationTests/IntegrationTests.csproj

help: ## Show this help message
	@echo 'Usage: make [target]'
	@echo ''
	@echo 'Available targets:'
	@awk 'BEGIN {FS = ":.*?## "} /^[a-zA-Z_-]+:.*?## / {printf "  %-20s %s\n", $$1, $$2}' $(MAKEFILE_LIST)

restore: ## Restore NuGet dependencies
	dotnet restore $(SOLUTION)

build: restore ## Build the solution
	dotnet build $(SOLUTION) --no-restore --configuration Release

test: ## Run all tests
	dotnet test $(TEST_UNIT) --configuration Release --verbosity normal
	dotnet test $(TEST_INTEGRATION) --configuration Release --verbosity normal

test-coverage: ## Run tests with coverage
	dotnet test $(TEST_UNIT) --configuration Release --collect:"XPlat Code Coverage" --results-directory ./coverage
	dotnet test $(TEST_INTEGRATION) --configuration Release --collect:"XPlat Code Coverage" --results-directory ./coverage

run: ## Run the WebApi locally
	dotnet run --project $(SOLUTION) --configuration Debug

docker-build: ## Build Docker image
	docker build -t $(DOCKER_IMAGE_NAME):$(DOCKER_TAG) .

docker-run: ## Run Docker container locally
	docker run --rm -p 8080:8080 \
		-e ASPNETCORE_ENVIRONMENT=Development \
		-e MongoDB__ConnectionString=mongodb://host.docker.internal:27017 \
		-e MongoDB__DatabaseName=LoginRegistrationsDev \
		$(DOCKER_IMAGE_NAME):$(DOCKER_TAG)

docker-compose-up: ## Start services with docker-compose
	docker-compose -f docker-compose.dev.yml up --build -d

docker-compose-down: ## Stop services with docker-compose
	docker-compose -f docker-compose.dev.yml down -v

docker-compose-logs: ## View docker-compose logs
	docker-compose -f docker-compose.dev.yml logs -f

clean: ## Clean build artifacts
	dotnet clean $(SOLUTION)
	rm -rf **/bin **/obj coverage

lint: ## Run linters (requires dotnet format tool)
	dotnet format $(SOLUTION) --verify-no-changes

# GCP Deployment targets
gcp-build: ## Build and push Docker image to GCP Artifact Registry
	@echo "Building and pushing to GCP Artifact Registry..."
	@read -p "Enter GCP Project ID: " PROJECT_ID; \
	gcloud builds submit --tag us-central1-docker.pkg.dev/$$PROJECT_ID/docker/$(DOCKER_IMAGE_NAME):$(DOCKER_TAG)

gcp-deploy-qa: ## Deploy to Cloud Run QA
	@echo "Deploying to Cloud Run QA..."
	@read -p "Enter GCP Project ID: " PROJECT_ID; \
	gcloud run deploy login-api-proceso-mensajes-qa \
		--image us-central1-docker.pkg.dev/$$PROJECT_ID/docker/$(DOCKER_IMAGE_NAME):$(DOCKER_TAG) \
		--region us-central1 \
		--platform managed \
		--allow-unauthenticated \
		--min-instances 0 \
		--max-instances 10 \
		--memory 512Mi \
		--cpu 1

gcp-deploy-prod: ## Deploy to Cloud Run Production
	@echo "Deploying to Cloud Run Production..."
	@read -p "Enter GCP Project ID: " PROJECT_ID; \
	gcloud run deploy login-api-proceso-mensajes-prod \
		--image us-central1-docker.pkg.dev/$$PROJECT_ID/docker/$(DOCKER_IMAGE_NAME):$(DOCKER_TAG) \
		--region us-central1 \
		--platform managed \
		--allow-unauthenticated \
		--min-instances 1 \
		--max-instances 50 \
		--memory 1Gi \
		--cpu 2








