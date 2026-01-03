# AI Assistant Context for PayHub.Reconciler

## Project Overview

This is a **PayHub.Reconciler** microservice built using Clean Architecture principles with .NET 8.

### Architecture Layers

1. **Domain Layer** (`PayHub.Reconciler.Domain`)
   - Contains business entities, domain events, and repository interfaces
   - No dependencies on other layers
   - Pure business logic

2. **Application Layer** (`PayHub.Reconciler.Application`)
   - Implements CQRS pattern using MediatR
   - Contains Commands (writes) and Queries (reads)
   - FluentValidation for request validation
   - DTOs for data transfer

3. **Infrastructure Layer** (`PayHub.Reconciler.Infrastructure`)
   - Entity Framework Core for data access
   - Repository implementations
   - External service integrations
   - Database provider: PostgreSQL

4. **API Layer** (`PayHub.Reconciler.Api`)
   - Minimal APIs for RESTful endpoints
   - Middleware pipeline
   - Authentication/Authorization
   - Health checks and metrics

5. **Common Layer** (`PayHub.Reconciler.Common`)
   - Shared utilities and helpers
   - Logging extensions
   - Cross-cutting concerns

6. **Worker Layer** (`PayHub.Reconciler.MainWorker`)
   - Background services
   - Periodic tasks

## Key Technologies

- .NET 8
- Entity Framework Core 8
- MediatR 12.2.0 (CQRS)
- FluentValidation 11.8.1
- Serilog 3.1.1 (Structured logging)
- Swagger/OpenAPI
- xUnit, Moq, FluentAssertions (Testing)
- Prometheus (Metrics)
- Docker & Kubernetes

## Code Conventions

### Naming
- Interfaces start with `I` (e.g., `IUserRepository`)
- Private fields use `_camelCase` (e.g., `_userRepository`)
- Classes, methods, properties use `PascalCase`
- Local variables and parameters use `camelCase`

### File Organization
- One class per file
- File name matches class name
- Use file-scoped namespaces

### CQRS Pattern
- **Commands**: For write operations, return operation results
- **Queries**: For read operations, return data DTOs
- Each command/query has its own handler
- Validators are separate classes

Example Command:
```csharp
public record CreateUserCommand(string Email, string FirstName, string LastName) : IRequest<Result<Guid>>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    // Implementation
}

public class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    // Validation rules
}
```

### Repository Pattern
- Interfaces defined in Domain or Application
- Implementations in Infrastructure
- Use async methods

### Dependency Injection
- Register services in `DependencyInjection.cs` files
- Use extension methods for service registration
- Follow dependency rule (dependencies point inward)

## Common Tasks

### Adding a New Entity

1. Create entity in `Domain/Entities/YourEntity.cs`
2. Add repository interface in `Domain/Interfaces/IYourEntityRepository.cs`
3. Configure entity in `Infrastructure/Data/Configurations/YourEntityConfiguration.cs`
4. Implement repository in `Infrastructure/Repositories/YourEntityRepository.cs`
5. Add DbSet to `ApplicationDbContext`
6. Create migration: `dotnet ef migrations add AddYourEntity`

### Adding a New Feature (CQRS)

1. Create command/query in `Application/Commands` or `Application/Queries`
2. Create handler for the command/query
3. Add validator using FluentValidation
4. Create endpoint in `Api/Endpoints/YourEntityEndpoints.cs`
5. Write tests

### Adding Middleware

1. Create middleware in `Api/Middlewares/YourMiddleware.cs`
2. Add extension method in `Api/Extensions/MiddlewareExtensions.cs`
3. Register in `Program.cs`

## Important Patterns

### Result Pattern
Used for operation results instead of exceptions:
```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string Error { get; }
}
```

### Validation Pipeline
FluentValidation automatically validates requests in MediatR pipeline.

### Health Checks
- Database health check registered in Infrastructure
- Custom health checks can be added

## Testing Guidelines

### Unit Tests
- Test business logic in isolation
- Mock dependencies using Moq
- Use FluentAssertions for readable assertions

### Integration Tests
- Use WebApplicationFactory<Program>
- In-memory database for testing
- Test full request/response flow

## Database Migrations

```bash
# Add migration
dotnet ef migrations add MigrationName --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api

# Update database
dotnet ef database update --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api

# Remove last migration
dotnet ef migrations remove --project src/PayHub.Reconciler.Infrastructure --startup-project src/PayHub.Reconciler.Api
```

## Important Notes for AI

1. **Always follow Clean Architecture**: Dependencies must point inward
2. **Use CQRS for all operations**: Separate reads and writes
3. **Validate all inputs**: Use FluentValidation
4. **Use async/await**: All I/O operations should be async
5. **Log appropriately**: Use structured logging with Serilog
6. **Return Result types**: Don't throw exceptions for business logic failures
7. **Write tests**: Every feature should have unit and integration tests

## Project Structure Quick Reference

```
src/
├── PayHub.Reconciler.Api/          - HTTP endpoints, middleware
├── PayHub.Reconciler.Application/  - Use cases, CQRS
├── PayHub.Reconciler.Domain/       - Entities, interfaces
├── PayHub.Reconciler.Infrastructure/ - Data access, external services
├── PayHub.Reconciler.Common/       - Shared utilities
└── PayHub.Reconciler.MainWorker/   - Background jobs

tests/
├── PayHub.Reconciler.UnitTests/
└── PayHub.Reconciler.IntegrationTests/
```

## Helpful Commands

```bash
# Build
dotnet build

# Run
dotnet run --project src/PayHub.Reconciler.Api

# Test
dotnet test

# Format code
dotnet format

# Docker
docker build -t PayHubName/Reconciler -f deploy/docker/Dockerfile .
docker-compose -f deploy/docker/docker-compose.yml up -d
```

## When Adding New Code

1. Determine which layer it belongs to
2. Follow existing patterns in that layer
3. Add appropriate tests
4. Update documentation if needed
5. Ensure it compiles and tests pass

## Questions to Ask Before Implementing

- Which layer does this belong to?
- Is this a command (write) or query (read)?
- What validation rules are needed?
- What are the edge cases?
- How should errors be handled?
- What should be logged?
- What tests are needed?
