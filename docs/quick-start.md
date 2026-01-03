# Quick Start Guide - PayHub.Reconciler

## Prerequisites

- .NET 8 SDK
- Docker Desktop (optional, for infrastructure services)
- Your chosen database:
  - PostgreSQL 16+ OR
  - SQL Server 2019+ OR
  - Use In-Memory database for development

## Local Development Setup

### Option 1: Using Docker Compose (Recommended)

```bash
# Start all infrastructure services
cd deploy/docker
docker-compose up -d
```

This starts:
- **Kafka**: localhost:9092
- **Valkey/Redis**: localhost:6379
- **QuestDB**: 
  - PostgreSQL protocol: localhost:8812
  - HTTP/REST API: localhost:9009
  - Web Console: http://localhost:9009
- **PostgreSQL**: localhost:5432
- **Prometheus**: http://localhost:9090
- **Grafana**: http://localhost:3001 (admin/admin)

### Option 2: Manual Setup

Install services individually on your machine.

## Configure Application

Update `src/PayHub.Reconciler.Api/appsettings.Development.json`:

```json
{
  "PostgreSQL": "PostgreSQL",
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=Reconciler_db;Username=postgres;Password=yourpassword"
  }
  ,"Kafka": {
    "BootstrapServers": "localhost:9092",
    "GroupId": "Reconciler-consumer-group"
  }
  ,"Valkey": {
    "ConnectionString": "localhost:6379"
  }
  ,"QuestDB": {
    "Host": "localhost",
    "PostgresPort": 8812,
    "HttpPort": 9009
  }
}
```

## Database Migrations

```bash
# Navigate to Infrastructure project
cd src/PayHub.Reconciler.Infrastructure

# Add initial migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update

# Or from solution root
dotnet ef migrations add InitialCreate --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api
dotnet ef database update --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api
```

## Run the Application

### Run API

```bash
cd src/PayHub.Reconciler.Api
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: http://localhost:5000/swagger
- Health Checks: http://localhost:5000/health

### Run Background Worker

```bash
cd src/PayHub.Reconciler.MainWorker
dotnet run
```

### Run All Tests

```bash
# From solution root
dotnet test

# Run specific test project
dotnet test tests/PayHub.Reconciler.UnitTests
dotnet test tests/PayHub.Reconciler.IntegrationTests

# With coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Verify Services

### Check Health

```bash
curl http://localhost:5000/health | jq
```

Should return:
```json
{
  "status": "Healthy",
  "entries": {
    "self": { "status": "Healthy" },
    "database": { "status": "Healthy" }
    ,"kafka": { "status": "Healthy" }
    ,"valkey": { "status": "Healthy" }
    ,"questdb": { "status": "Healthy" }
  }
}
```

### Check Metrics

```bash
# Prometheus metrics
curl http://localhost:5000/metrics
```

### Test API Endpoints

```bash
# Create a user
curl -X POST http://localhost:5000/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }'

# Get all users
curl http://localhost:5000/api/users
```

## Development Workflow

### 1. Add New Feature

```bash
# 1. Create domain entity in Domain/Entities
# 2. Add repository interface in Domain/Interfaces
# 3. Create commands/queries in Application/Commands or Application/Queries
# 4. Add validators in Application/Validators
# 5. Implement repository in Infrastructure/Repositories
# 6. Create API endpoints in Api/Endpoints
# 7. Write tests
```

### 2. Run Code Quality Checks

```bash
# Format code
dotnet format

# Build
dotnet build

# Run tests
dotnet test

# Check for outdated packages
dotnet list package --outdated
```

### 3. Database Changes

```bash
# Add migration
dotnet ef migrations add YourMigrationName --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api

# Review migration file
# Then apply
dotnet ef database update --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api

# Rollback if needed
dotnet ef database update PreviousMigrationName --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api

# Remove last migration (if not applied)
dotnet ef migrations remove --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api
```

## Docker Deployment

### Build Image

```bash
docker build -t PayHubName/Reconciler:latest -f deploy/docker/Dockerfile .
```

### Run Container

```bash
docker run -d \
  -p 5000:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__DefaultConnection="your-connection-string" \
  PayHubName/Reconciler:latest
```

### Docker Compose

```bash
cd deploy/docker
docker-compose up -d
```

## Kubernetes Deployment

```bash
# Apply configurations
kubectl apply -f deploy/k8s/

# Check status
kubectl get pods
kubectl get services

# View logs
kubectl logs -f deployment/PayHub-Reconciler

# Delete deployment
kubectl delete -f deploy/k8s/
```

## Monitoring

### Prometheus
- **URL**: http://localhost:9090
- **Metrics**: Application metrics are scraped from `/metrics`

### Grafana
- **URL**: http://localhost:3001
- **Default Credentials**: admin/admin
- **Dashboards**: Pre-configured dashboards in `monitoring/grafana/dashboards/`

### Application Logs
- **Console**: Structured JSON logs
- **Files**: `logs/log-*.txt` (rolling daily)
- **Serilog Configuration**: `appsettings.json`

## Troubleshooting

### Database Connection Failed

```bash
# Check if database is running
docker ps | grep postgres
# Test connection
psql -h localhost -p 5432 -U postgres
```

### Kafka Connection Issues

```bash
# Check if Kafka is running
docker ps | grep kafka

# Test connection
telnet localhost 9092

# View Kafka logs
docker logs <kafka-container-id>
```

### Redis/Valkey Connection Timeout

```bash
# Check if Redis is running
docker ps | grep redis

# Test connection
redis-cli -h localhost -p 6379 ping
# Should return: PONG
```

### Port Already in Use

```bash
# Find process using port 5000
lsof -i :5000

# Kill process
kill -9 <PID>

# Or use different port
dotnet run --urls "http://localhost:5050"
```

### Clean Build

```bash
# Clean all projects
dotnet clean

# Remove all bin/obj folders
find . -name "bin" -o -name "obj" | xargs rm -rf

# Restore and rebuild
dotnet restore
dotnet build
```

## Environment Variables

Set these environment variables for different configurations:

```bash
# Database
export PostgreSQL="PostgreSQL"
export ConnectionStrings__DefaultConnection="Host=localhost;Database=mydb;Username=postgres;Password=pass"

# Logging
export Serilog__MinimumLevel__Default="Information"

# CORS
export Cors__AllowedOrigins__0="http://localhost:3000"

# Kafka
export Kafka__BootstrapServers="localhost:9092"
export Kafka__GroupId="my-consumer-group"

# Redis/Valkey
export Valkey__ConnectionString="localhost:6379"
```

## Next Steps

1. **Customize Domain**: Add your business entities in `src/PayHub.Reconciler.Domain/Entities`
2. **Add Use Cases**: Create commands and queries in `src/PayHub.Reconciler.Application`
3. **Create Endpoints**: Add API endpoints in `src/PayHub.Reconciler.Api/Endpoints`
4. **Write Tests**: Add comprehensive tests in `tests/`
5. **Configure CI/CD**: Set up your deployment pipeline
6. **Add Documentation**: Update API documentation and README

## Useful Commands Reference

```bash
# Build
dotnet build
dotnet build -c Release

# Test
dotnet test
dotnet test --logger "console;verbosity=detailed"
dotnet test /p:CollectCoverage=true

# Run
dotnet run --project src/PayHub.Reconciler.Api
dotnet watch run --project src/PayHub.Reconciler.Api

# Format
dotnet format
dotnet format --verify-no-changes

# Package management
dotnet list package
dotnet list package --outdated
dotnet add package PackageName

# EF Core
dotnet ef migrations add MigrationName --project src/PayHub.Reconciler.Infrastructure
dotnet ef database update --project src/PayHub.Reconciler.Infrastructure
dotnet ef migrations list --project src/PayHub.Reconciler.Infrastructure

# Docker
docker build -t myapp .
docker run -d -p 5000:8080 myapp
docker-compose up -d
docker-compose down

# Kubernetes
kubectl apply -f deploy/k8s/
kubectl get all
kubectl logs -f pod/pod-name
kubectl delete -f deploy/k8s/
```

## Resources

- **API Documentation**: http://localhost:5000/swagger
- **Health Checks**: http://localhost:5000/health
- **Metrics**: http://localhost:5000/metrics
- **Architecture Decisions**: `docs/ADR/`
- **Full Documentation**: `docs/`

## Support

For issues or questions:
1. Check health endpoint: `/health`
2. Review application logs: `logs/log-*.txt`
3. Check infrastructure logs: `docker logs <container>`
4. Consult documentation in `docs/` folder
5. Review ADR documents for architectural decisions
