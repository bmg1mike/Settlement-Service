# Ruby Clean Architecture Template - Distribution Package

## 📦 Package Contents

This package contains the **PhroneIQ Clean Architecture Template** v1.0.0 - a comprehensive .NET 8.0 microservice template.

### What's Included

- ✅ **NuGet Template Package**: `PhroneIQ.CleanArchitecture.Template.1.0.0.nupkg`
- ✅ **Installation Scripts**: For Windows and macOS/Linux
- ✅ **Complete Documentation**: Template features and usage guide
- ✅ **Quick Start Examples**: Common use cases

---

## 🚀 Quick Start

### Installation

#### Option 1: Using Installation Script (Recommended)

**Windows:**
```cmd
install-template.bat
```

**macOS/Linux:**
```bash
chmod +x install-template.sh
./install-template.sh
```

#### Option 2: Manual Installation

```bash
dotnet new install PhroneIQ.CleanArchitecture.Template.1.0.0.nupkg
```

### Create Your First Project

```bash
# Basic project with all features
dotnet new ruby-clean-template -n MyMicroservice

# Specify your company name
dotnet new ruby-clean-template -n OrdersService --company-name Acme

# Choose SQL Server instead of PostgreSQL
dotnet new ruby-clean-template -n PaymentService --database SqlServer

# Lightweight API without messaging/caching
dotnet new ruby-clean-template -n WeatherApi \
  --include-kafka false \
  --include-redis false \
  --include-questdb false \
  --include-worker false
```

---

## 📋 Template Parameters

| Parameter | Short | Type | Default | Description |
|-----------|-------|------|---------|-------------|
| `--company-name` | `-cn` | string | MyPayHub | PayHub/organization name |
| `--author` | `-a` | string | Your Name | Project author |
| `--description` | `-d` | string | A microservice... | Project description |
| `--database` | `-db` | choice | PostgreSQL | Database (PostgreSQL, SqlServer, InMemory) |
| `--include-docker` | `--docker` | bool | true | Docker & Kubernetes files |
| `--include-kafka` | `--kafka` | bool | true | Kafka messaging |
| `--include-redis` | `--redis` | bool | true | Redis/Valkey caching |
| `--include-questdb` | `--questdb` | bool | true | QuestDB time-series DB |
| `--include-worker` | `--worker` | bool | true | Background worker service |
| `--skip-restore` | `-sr` | bool | false | Skip NuGet restore |

---

## 🎯 Features

### Architecture & Patterns
- ✅ **Clean Architecture** - Domain, Application, Infrastructure, API layers
- ✅ **CQRS** with MediatR
- ✅ **Result<T> Pattern** for error handling
- ✅ **Repository Pattern** with EF Core
- ✅ **API Versioning** (v1, v2 examples)

### Resilience & Reliability
- ✅ **Polly Resilience Policies** - Retry, Circuit Breaker, Timeout, Bulkhead
- ✅ **Health Checks** with UI dashboard
- ✅ **FluentValidation** for input validation

### Observability
- ✅ **OpenTelemetry** - Distributed tracing & metrics
- ✅ **Prometheus Metrics** endpoint
- ✅ **Serilog** structured logging
- ✅ **Health Checks UI** dashboard

### Integration Options
- ✅ **Kafka** messaging (optional)
- ✅ **Redis/Valkey** caching (optional)
- ✅ **QuestDB** time-series database (optional)
- ✅ **Background Worker** service (optional)

### Development & Testing
- ✅ **Swagger/OpenAPI** documentation
- ✅ **JWT Authentication** ready
- ✅ **Unit Tests** with xUnit
- ✅ **Integration Tests** with Testcontainers
- ✅ **Docker & Kubernetes** deployment files

---

## 💡 Common Use Cases

### 1. Full-Stack Microservice
```bash
dotnet new ruby-clean-template -n EcommerceOrders \
  --company-name MyRetail \
  --kafka true \
  --redis true \
  --worker true
```

### 2. Simple REST API
```bash
dotnet new ruby-clean-template -n ProductCatalog \
  --kafka false \
  --redis false \
  --questdb false \
  --worker false
```

### 3. Event-Driven Service
```bash
dotnet new ruby-clean-template -n NotificationService \
  --kafka true \
  --worker true \
  --questdb false
```

### 4. Analytics/Metrics Service
```bash
dotnet new ruby-clean-template -n MetricsCollector \
  --questdb true \
  --kafka true \
  --redis true
```

---

## 🔧 After Creating Your Project

1. **Navigate to project folder**:
   ```bash
   cd YourReconciler
   ```

2. **Restore packages** (if not done automatically):
   ```bash
   dotnet restore
   ```

3. **Build the solution**:
   ```bash
   dotnet build
   ```

4. **Run tests**:
   ```bash
   dotnet test
   ```

5. **Update connection strings** in `src/YourProject.Api/appsettings.Development.json`

6. **Run the API**:
   ```bash
   cd src/PayHubName.Reconciler.Api
   dotnet run
   ```

7. **Access services**:
   - Swagger UI: https://localhost:7001/swagger
   - Health Checks: https://localhost:7001/health
   - Health UI: https://localhost:7001/healthchecks-ui
   - Metrics: https://localhost:7001/metrics

---

## 🐳 Docker Quick Start

```bash
# Start infrastructure services (PostgreSQL, Redis, Kafka)
cd deploy/docker
docker-compose up -d

# Build and run your API
docker build -t your-api .
docker run -p 8080:8080 your-api
```

---

## 📚 Documentation

After creating a project, check these files:
- `README.md` - Project-specific documentation
- `USAGE.md` - Quick reference guide
- `TEMPLATE_README.md` - Full template documentation
- `docs/` - Detailed architecture documentation

---

## 🔄 Updating the Template

To install a newer version:

```bash
# Uninstall current version
dotnet new uninstall PhroneIQ.CleanArchitecture.Template

# Install new version
dotnet new install PhroneIQ.CleanArchitecture.Template.X.Y.Z.nupkg
```

---

## 🗑️ Uninstalling

```bash
dotnet new uninstall PhroneIQ.CleanArchitecture.Template
```

---

## 💼 Support

For questions or issues:
- Contact: Your DevOps Team
- Internal Wiki: [Link to your internal documentation]
- Template Version: 1.0.0
- .NET Version: 8.0

---

## 📄 License

This template is provided by **PhroneIQ Ltd** for internal use.

Copyright © 2025 PhroneIQ Ltd

---

**Happy Coding! 🎉**
