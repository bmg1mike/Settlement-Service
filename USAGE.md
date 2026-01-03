# Ruby Clean Architecture Template - Usage Guide

## Quick Start

### 1. Install the Template

```bash
dotnet new install /path/to/RubyTemplate
```

Or from NuGet (once published):
```bash
dotnet new install RubyTemplate.Clean.Architecture
```

### 2. Create a New Project

**Basic usage** (with defaults):
```bash
dotnet new ruby-clean-template -n MyAwesomeService
cd MyAwesomeService
dotnet build
dotnet test
```

### 3. Run the Project

**Run the API:**
```bash
cd src/MyPayHub.MyAwesomeService.Api
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `http://localhost:5001`
- Swagger UI: `http://localhost:5000/swagger`

**Run the Background Worker:**
```bash
cd src/MyPayHub.MyAwesomeService.MainWorker
dotnet run
```

## Template Parameters

### PayHub Name
```bash
dotnet new ruby-clean-template -n MyService -C "Acme Corporation"
# Result: Acme_Corporation.MyService.*
```

### Author
```bash
dotnet new ruby-clean-template -n MyService -A "John Doe"
# Adds author metadata to projects
```

### Database Provider

**PostgreSQL** (default):
```bash
dotnet new ruby-clean-template -n MyService -Da PostgreSQL
```

**SQL Server**:
```bash
dotnet new ruby-clean-template -n MyService -Da SqlServer
```

**In-Memory** (for testing):
```bash
dotnet new ruby-clean-template -n MyService -Da InMemory
```

### Optional Features

**Include Kafka** (event streaming):
```bash
dotnet new ruby-clean-template -n MyService --IncludeKafka true
```

**Include Redis/Valkey** (distributed caching):
```bash
dotnet new ruby-clean-template -n MyService --IncludeRedis true
```

**Include QuestDB** (time-series database):
```bash
dotnet new ruby-clean-template -n MyService --IncludeQuestDB true
```

**Include Docker** (containerization):
```bash
dotnet new ruby-clean-template -n MyService --IncludeDocker true
```

**Exclude Worker** (if you don't need background processing):
```bash
dotnet new ruby-clean-template -n MyService --IncludeWorker false
```

## Full Example with All Options

```bash
dotnet new ruby-clean-template \
  -n ProductCatalog \
  -C "TechCorp" \
  -A "Jane Smith" \
  -Da PostgreSQL \
  --IncludeKafka true \
  --IncludeRedis true \
  --IncludeDocker true \
  --IncludeWorker true
```

This creates:
- **Namespace**: `TechCorp.ProductCatalog.*`
- **Database**: PostgreSQL with EF Core
- **Features**: Kafka, Redis, Docker, Background Worker
- **Projects**: 8 total (API, Application, Domain, Infrastructure, Common, Worker, 2 Test projects)

## Project Structure

```
YourProject/
├── src/
│   ├── PayHub.Reconciler.Api/          # Web API with Minimal APIs
│   ├── PayHub.Reconciler.Application/  # CQRS, MediatR, Business Logic
│   ├── PayHub.Reconciler.Domain/       # Entities, Interfaces
│   ├── PayHub.Reconciler.Infrastructure/ # EF Core, Repositories
│   ├── PayHub.Reconciler.Common/       # Shared utilities
│   └── PayHub.Reconciler.MainWorker/   # Background services
├── tests/
│   ├── PayHub.Reconciler.UnitTests/
│   └── PayHub.Reconciler.IntegrationTests/
├── deploy/                               # Docker & Kubernetes configs (if enabled)
├── PayHub.Reconciler.sln
└── README.md
```

## Built-in Features

✅ **Clean Architecture** with proper layer separation  
✅ **CQRS Pattern** using MediatR  
✅ **Automatic Validation** with FluentValidation  
✅ **Entity Framework Core** with multi-provider support  
✅ **Structured Logging** with Serilog  
✅ **Health Checks** for API and database  
✅ **Swagger/OpenAPI** documentation  
✅ **Rate Limiting** configured  
✅ **CORS** support  
✅ **Correlation IDs** for request tracking  
✅ **Global Exception Handling**  
✅ **Prometheus Metrics** endpoint  
✅ **xUnit Tests** with Moq and FluentAssertions  

## Next Steps After Creation

1. **Update Connection String** in `appsettings.json`
2. **Add Database Migration**:
   ```bash
   cd src/PayHub.Reconciler.Infrastructure
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
3. **Configure External Services** (if enabled):
   - Kafka broker settings
   - Redis connection string
   - QuestDB connection
4. **Implement Your Domain Logic**:
   - Add entities in `Domain/Entities`
   - Create CQRS commands/queries in `Application`
   - Add endpoints in `Api/Endpoints`

## Uninstall Template

```bash
dotnet new uninstall /path/to/RubyTemplate
```

## Troubleshooting

### Build Fails
```bash
dotnet clean
dotnet restore
dotnet build
```

### Database Connection Issues
Check your connection string in `appsettings.json` and ensure your database server is running.

### Test Failures
Integration tests use in-memory database by default. No external dependencies needed.

## Support

For issues and questions, check the template README.md or visit the repository.
