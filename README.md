# PayHub.Reconciler

A microservice following Clean Architecture principles

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
PayHub.Reconciler/
├── src/
│   ├── PayHub.Reconciler.Api/          # Presentation Layer (ASP.NET Core Minimal API)
│   ├── PayHub.Reconciler.Application/  # Application Layer (CQRS, Use Cases)
│   ├── PayHub.Reconciler.Domain/       # Domain Layer (Entities, Interfaces)
│   ├── PayHub.Reconciler.Infrastructure/ # Infrastructure Layer (EF Core, External Services)
│   ├── PayHub.Reconciler.Common/       # Shared Utilities
│   └── PayHub.Reconciler.MainWorker/   # Background Worker Service
└── tests/
    ├── PayHub.Reconciler.UnitTests/
    └── PayHub.Reconciler.IntegrationTests/
```

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 14+ (for production)
- Docker & Docker Compose (optional, for containerized deployment)
- Apache Kafka (optional, for messaging)
- Redis/Valkey (optional, for caching)

### Build and Run

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the API
cd src/PayHub.Reconciler.Api
dotnet run

# The API will be available at:
# - HTTP: http://localhost:5000
# - HTTPS: https://localhost:5001
# - Swagger UI: https://localhost:5001
```

### Run Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true
```

### Docker

```bash
# Build and run with Docker Compose
docker-compose up --build

# Stop containers
docker-compose down
```

## 📋 Features

- ✅ **Clean Architecture** - Clear separation of concerns
- ✅ **CQRS Pattern** - Command Query Responsibility Segregation with MediatR
- ✅ **Repository Pattern** - Data access abstraction
- ✅ **Validation** - FluentValidation with automatic pipeline behavior
- ✅ **API Documentation** - Swagger/OpenAPI
- ✅ **Health Checks** - Built-in health monitoring
- ✅ **Logging** - Structured logging with Serilog
- ✅ **Metrics** - Prometheus metrics integration
- ✅ **Rate Limiting** - Built-in rate limiting
- ✅ **CORS** - Configurable CORS policies
- ✅ **Exception Handling** - Global exception middleware
- ✅ **Correlation ID** - Request tracking
- ✅ **Kafka Integration** - Event streaming support
- ✅ **Redis Caching** - Distributed caching
- ✅ **QuestDB** - Time-series data storage
- ✅ **Docker Support** - Containerized deployment
- ✅ **Kubernetes** - K8s manifests included

## 🗄️ Database

This project uses **PostgreSQL** as the primary database.

### Migrations

```bash
# Add a migration
cd src/PayHub.Reconciler.Infrastructure
dotnet ef migrations add MigrationName -s ../PayHub.Reconciler.Api

# Update database
dotnet ef database update -s ../PayHub.Reconciler.Api
```

## 📊 API Endpoints

### Health Checks
- `GET /health` - Overall health status
- `GET /health/ready` - Readiness probe
- `GET /health/live` - Liveness probe

### Metrics
- `GET /metrics` - Prometheus metrics

### API Documentation
- `GET /` - Swagger UI (Development only)
- `GET /swagger/v1/swagger.json` - OpenAPI specification

## ⚙️ Configuration

Configuration is managed through `appsettings.json` and environment variables.

### Database Connection
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=PayHub_Reconciler;Username=postgres;Password=postgres"
  },
  "PostgreSQL": "PostgreSQL"
}
```

### Kafka Configuration
```json
{
  "Kafka": {
    "BootstrapServers": "localhost:9092",
    "GroupId": "company-reconciler-group"
  }
}
```

### Redis Configuration
```json
{
  "Valkey": {
    "ConnectionString": "localhost:6379",
    "DefaultDatabase": 0
  }
}
```

## 🧪 Testing

The solution includes two test projects:

- **UnitTests** - Fast, isolated unit tests
- **IntegrationTests** - End-to-end integration tests

```bash
# Run all tests
dotnet test

# Run only unit tests
dotnet test --filter "FullyQualifiedName~UnitTests"

# Run only integration tests
dotnet test --filter "FullyQualifiedName~IntegrationTests"
```

## 📝 Development Guidelines

### Adding a New Entity

1. Create entity in `Domain/Entities/`
2. Add DbSet to `ApplicationDbContext`
3. Create entity configuration in `Infrastructure/Persistence/Configurations/`
4. Create repository interface in `Domain/Interfaces/`
5. Implement repository in `Infrastructure/Repositories/`
6. Add migration

### Adding a New Feature

1. Create command/query in `Application/Commands/` or `Application/Queries/`
2. Create handler for the command/query
3. Add validator in `Application/Validators/`
4. Create endpoint in `Api/Endpoints/`
5. Add tests

## 🔒 Security

- JWT Authentication configured (implement token validation)
- HTTPS enforced in production
- CORS policies configurable
- Rate limiting enabled
- Input validation with FluentValidation

## 📦 Dependencies

Key dependencies and their purposes:

- **MediatR** - CQRS implementation
- **FluentValidation** - Input validation
- **Entity Framework Core** - ORM
- **Serilog** - Structured logging
- **Swashbuckle** - Swagger/OpenAPI
- **Prometheus** - Metrics
- **Confluent.Kafka** - Kafka client
- **StackExchange.Redis** - Redis client

## 🚢 Deployment

### Docker

```bash
docker build -t company-reconciler:latest .
docker run -p 5000:8080 company-reconciler:latest
```

### Kubernetes

```bash
kubectl apply -f deploy/k8s/
```

### Production Considerations

- Set `ASPNETCORE_ENVIRONMENT=Production`
- Configure proper connection strings
- Set up monitoring and alerting
- Configure log aggregation
- Set up backup and disaster recovery
- Review security settings

## 📄 License

Copyright © PayHub 2024-2025

## 👥 Authors

- Your Name

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

---

**Generated from Ruby Clean Architecture Template**
