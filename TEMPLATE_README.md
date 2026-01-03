# Ruby Clean Architecture .NET Template

A professional, production-ready .NET 8 template following Clean Architecture principles with CQRS, Domain-Driven Design, and modern best practices.

## 🚀 Installation

### Install the Template

```bash
# Navigate to the template directory
cd /Users/OlawoleTech/Documents/PhroneIQLtd/Projects/DotNetTemplateProject/RubyTemplate

# Install the template
dotnet new install ./
```

### Verify Installation

```bash
dotnet new list | grep ruby
```

You should see:
```
ruby-clean-template    Clean Architecture Microservice (Ruby Template)    [C#]    Web/WebAPI/Microservice/Clean Architecture/CQRS
```

## 📖 Usage

### Basic Usage

Create a new project with default settings:

```bash
dotnet new ruby-clean-template -n MyAwesomeProject
cd MyAwesomeProject
```

### Advanced Usage

Create a project with custom parameters:

```bash
dotnet new ruby-clean-template \
  -n MyAwesomeProject \
  -c MyPayHub \
  -a "John Doe" \
  -d "An awesome microservice for my business" \
  --PostgreSQL PostgreSQL \
  --Port 8080 \
  --HttpsPort 8443 \
  --IncludeDocker true \
  --IncludeKafka true \
  --IncludeRedis true \
  --IncludeQuestDB false \
  --IncludeWorker true
```

## ⚙️ Template Parameters

| Parameter | Short | Description | Default | Options |
|-----------|-------|-------------|---------|---------|
| `--Reconciler` | `-n` | Project name | MyMicroservice | Any valid name |
| `--PayHubName` | `-c` | PayHub/Organization name | MyPayHub | Any valid name |
| `--Author` | `-a` | Author name | Your Name | Any string |
| `--Description` | `-d` | Project description | A microservice following Clean Architecture principles | Any string |
| `--Port` | | HTTP port | 5000 | Any valid port |
| `--HttpsPort` | | HTTPS port | 5001 | Any valid port |
| `--PostgreSQL` | | Database to use | PostgreSQL | PostgreSQL, SqlServer, InMemory |
| `--IncludeDocker` | | Include Docker files | true | true, false |
| `--IncludeKafka` | | Include Kafka integration | true | true, false |
| `--IncludeRedis` | | Include Redis caching | true | true, false |
| `--IncludeQuestDB` | | Include QuestDB time-series | true | true, false |
| `--IncludeWorker` | | Include background worker | true | true, false |
| `--SkipRestore` | | Skip package restore | false | true, false |

## 📋 Examples

### Create a Minimal API Project

```bash
dotnet new ruby-clean-template \
  -n SimpleApi \
  --PostgreSQL InMemory \
  --IncludeDocker false \
  --IncludeKafka false \
  --IncludeRedis false \
  --IncludeQuestDB false \
  --IncludeWorker false
```

### Create a Full-Featured Microservice

```bash
dotnet new ruby-clean-template \
  -n AdvancedService \
  -c Acme Corp \
  -a "Jane Developer" \
  --PostgreSQL PostgreSQL \
  --IncludeDocker true \
  --IncludeKafka true \
  --IncludeRedis true \
  --IncludeQuestDB true \
  --IncludeWorker true
```

### Create with SQL Server

```bash
dotnet new ruby-clean-template \
  -n SqlServerProject \
  --PostgreSQL SqlServer
```

## 🏗️ Generated Project Structure

```
MyAwesomeProject/
├── src/
│   ├── MyPayHub.MyAwesomeProject.Api/          # Web API (Minimal API)
│   ├── MyPayHub.MyAwesomeProject.Application/  # Use Cases (CQRS)
│   ├── MyPayHub.MyAwesomeProject.Domain/       # Domain Entities
│   ├── MyPayHub.MyAwesomeProject.Infrastructure/ # Data Access
│   ├── MyPayHub.MyAwesomeProject.Common/       # Shared Code
│   └── MyPayHub.MyAwesomeProject.MainWorker/   # Background Worker (optional)
├── tests/
│   ├── MyPayHub.MyAwesomeProject.UnitTests/
│   └── MyPayHub.MyAwesomeProject.IntegrationTests/
├── deploy/ (optional)
│   ├── docker/
│   └── k8s/
├── MyPayHub.MyAwesomeProject.sln
├── Directory.Build.props
├── Directory.Packages.props
├── .editorconfig
├── .gitignore
└── README.md
```

## 🎯 Features

The template includes:

- ✅ **Clean Architecture** - Proper dependency direction
- ✅ **CQRS with MediatR** - Command Query Responsibility Segregation
- ✅ **Repository Pattern** - Data access abstraction
- ✅ **FluentValidation** - Automatic request validation
- ✅ **Entity Framework Core** - ORM with migrations
- ✅ **Swagger/OpenAPI** - API documentation
- ✅ **Health Checks** - Application health monitoring
- ✅ **Serilog** - Structured logging
- ✅ **Prometheus Metrics** - Performance monitoring
- ✅ **Rate Limiting** - Request throttling
- ✅ **CORS** - Cross-origin resource sharing
- ✅ **Exception Handling** - Global error handling
- ✅ **Correlation ID** - Request tracking
- ✅ **Soft Delete** - Entity soft deletion
- ✅ **Audit Trail** - Created/Modified tracking
- ✅ **Docker Support** - Container deployment (optional)
- ✅ **Kubernetes** - K8s manifests (optional)
- ✅ **Kafka** - Event streaming (optional)
- ✅ **Redis** - Distributed caching (optional)
- ✅ **QuestDB** - Time-series database (optional)
- ✅ **Background Worker** - Long-running tasks (optional)
- ✅ **Unit Tests** - xUnit test project
- ✅ **Integration Tests** - End-to-end testing

## 🚦 Quick Start (After Generation)

### 1. Build the Solution

```bash
cd MyAwesomeProject
dotnet build
```

### 2. Run the API

```bash
cd src/MyPayHub.MyAwesomeProject.Api
dotnet run
```

### 3. Access Swagger UI

Open your browser: `https://localhost:5001`

### 4. Run Tests

```bash
dotnet test
```

### 5. Create a Migration (if using PostgreSQL/SQL Server)

```bash
cd src/MyPayHub.MyAwesomeProject.Infrastructure
dotnet ef migrations add InitialCreate -s ../MyPayHub.MyAwesomeProject.Api
dotnet ef database update -s ../MyPayHub.MyAwesomeProject.Api
```

## 📊 API Endpoints

After running the project, the following endpoints are available:

- `GET /health` - Health check
- `GET /health/ready` - Readiness probe
- `GET /health/live` - Liveness probe
- `GET /metrics` - Prometheus metrics
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create new user
- `DELETE /api/users/{id}` - Delete user

## 🗄️ Database Configuration

### PostgreSQL (Default)

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=MyDb;Username=postgres;Password=postgres"
  },
  "PostgreSQL": "PostgreSQL"
}
```

### SQL Server

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "PostgreSQL": "SqlServer"
}
```

### In-Memory (Development)

Update `appsettings.Development.json`:

```json
{
  "PostgreSQL": "InMemory"
}
```

## 🐳 Docker Support

If you included Docker support:

```bash
# Build and run
docker-compose up --build

# Stop
docker-compose down
```

## 🧪 Testing

### Run All Tests

```bash
dotnet test
```

### Run Unit Tests Only

```bash
dotnet test --filter "FullyQualifiedName~UnitTests"
```

### Run Integration Tests Only

```bash
dotnet test --filter "FullyQualifiedName~IntegrationTests"
```

### Run with Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## 🔧 Customization

### Adding New Entities

1. Create entity in `Domain/Entities/`
2. Add repository interface in `Domain/Interfaces/`
3. Implement repository in `Infrastructure/Repositories/`
4. Add DbSet to `ApplicationDbContext`
5. Create commands/queries in `Application/`
6. Add endpoints in `Api/Endpoints/`
7. Create migration

### Adding New Features

Follow CQRS pattern:
- Commands for writes
- Queries for reads
- Validators for input validation
- Handlers for business logic

## 📦 Included NuGet Packages

- **MediatR** 12.2.0 - CQRS implementation
- **FluentValidation** 11.8.1 - Input validation
- **EF Core** 8.0.0 - ORM
- **Serilog** 3.1.1 - Logging
- **Swashbuckle** 6.5.0 - Swagger
- **Prometheus** 8.0.1 - Metrics
- **xUnit** 2.6.2 - Testing
- **Moq** 4.20.70 - Mocking
- **FluentAssertions** 6.12.0 - Test assertions

## 🔄 Updating the Template

If you modify the template:

```bash
# Uninstall old version
dotnet new uninstall /Users/OlawoleTech/Documents/PhroneIQLtd/Projects/DotNetTemplateProject/RubyTemplate

# Reinstall updated version
dotnet new install /Users/OlawoleTech/Documents/PhroneIQLtd/Projects/DotNetTemplateProject/RubyTemplate
```

## 🐛 Troubleshooting

### Template Not Found

```bash
dotnet new list
```

If not listed, reinstall:

```bash
dotnet new install /Users/OlawoleTech/Documents/PhroneIQLtd/Projects/DotNetTemplateProject/RubyTemplate
```

### Build Errors

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Database Connection Issues

- Check connection string
- Ensure database server is running
- Verify credentials
- Try InMemory provider for quick testing

## 📄 License

Copyright © 2024-2025 PhroneIQ Ltd

## 👥 Support

For issues or questions:
- Check the generated README.md in your project
- Review the code documentation
- Examine the example implementations

## 🎉 Credits

**Ruby Clean Architecture Template**  
Created by: PhroneIQ Ltd  
Based on: Clean Architecture principles by Robert C. Martin

---

**Happy Coding! 🚀**
