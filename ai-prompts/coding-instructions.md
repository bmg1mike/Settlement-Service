# Coding Instructions for AI Assistants

## General Principles

1. **Follow Clean Architecture strictly**
   - Domain has no dependencies
   - Application depends only on Domain
   - Infrastructure depends on Application and Domain
   - API depends on all layers but doesn't contain business logic

2. **Use CQRS pattern consistently**
   - All write operations go through Commands
   - All read operations go through Queries
   - Each has a dedicated handler

3. **Validate everything**
   - Use FluentValidation for all commands and queries
   - Validate at the application boundary
   - Return meaningful validation errors

4. **Async all the way**
   - Use async/await for all I/O operations
   - Don't mix sync and async code
   - Use `Task<T>` return types

5. **Proper error handling**
   - Use Result<T> pattern for expected failures
   - Only throw exceptions for unexpected errors
   - Log all errors with context

## Code Style

### Naming Conventions
```csharp
// Interfaces
public interface IUserRepository { }

// Classes
public class UserRepository : IUserRepository { }

// Private fields
private readonly IUserRepository _userRepository;

// Methods
public async Task<Result<User>> CreateUserAsync(CreateUserCommand command) { }

// Constants
private const int MaxRetryAttempts = 3;

// Local variables
var user = new User();
```

### File Organization
```csharp
// File-scoped namespace
namespace PayHub.Reconciler.Application.Commands.Users;

// Single class per file
public class CreateUserCommand : IRequest<Result<Guid>>
{
    public string Email { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
}
```

### Dependency Injection
```csharp
// Constructor injection
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(
        IUserRepository userRepository,
        ILogger<CreateUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }
}
```

## Specific Patterns

### Creating a Command

```csharp
// 1. Command record
public record CreateUserCommand(
    string Email,
    string FirstName,
    string LastName) : IRequest<Result<Guid>>;

// 2. Validator
public class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("Valid email is required");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(50);
    }
}

// 3. Handler
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(
        IUserRepository userRepository,
        ILogger<CreateUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<Result<Guid>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Check if user exists
            var existingUser = await _userRepository
                .GetByEmailAsync(request.Email, cancellationToken);

            if (existingUser != null)
            {
                return Result<Guid>.Failure("User already exists");
            }

            // Create user entity
            var user = User.Create(
                request.Email,
                request.FirstName,
                request.LastName);

            // Save to repository
            await _userRepository.AddAsync(user, cancellationToken);
            await _userRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User created successfully with ID: {UserId}",
                user.Id);

            return Result<Guid>.Success(user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return Result<Guid>.Failure("An error occurred while creating the user");
        }
    }
}
```

### Creating a Query

```csharp
// 1. Query record
public record GetUserByIdQuery(Guid Id) : IRequest<Result<UserDto>>;

// 2. Handler
public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository
            .GetByIdAsync(request.Id, cancellationToken);

        if (user == null)
        {
            return Result<UserDto>.Failure("User not found");
        }

        var dto = new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            CreatedAt = user.CreatedAt
        };

        return Result<UserDto>.Success(dto);
    }
}
```

### Creating an Endpoint

```csharp
public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .WithOpenApi();

        group.MapPost("/", CreateUser)
            .WithName("CreateUser")
            .WithSummary("Create a new user")
            .Produces<Guid>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapGet("/{id:guid}", GetUserById)
            .WithName("GetUserById")
            .WithSummary("Get user by ID")
            .Produces<UserDto>()
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> CreateUser(
        CreateUserCommand command,
        IMediator mediator,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new user: {Email}", command.Email);

        var result = await mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return Results.BadRequest(result.Error);
        }

        logger.LogInformation("User created successfully with ID: {UserId}", result.Value);

        return Results.Created($"/api/users/{result.Value}", result.Value);
    }

    private static async Task<IResult> GetUserById(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.NotFound(result.Error);
    }
}
```

### Creating an Entity

```csharp
public class User : BaseEntity
{
    // Private constructor for EF Core
    private User() { }

    // Properties with private setters
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;

    // Factory method
    public static User Create(string email, string firstName, string lastName)
    {
        // Validate
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        // Create instance
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        return user;
    }

    // Business logic methods
    public void UpdateEmail(string newEmail)
    {
        if (string.IsNullOrWhiteSpace(newEmail))
            throw new ArgumentException("Email cannot be empty", nameof(newEmail));

        Email = newEmail;
        UpdatedAt = DateTime.UtcNow;
    }
}
```

### Repository Implementation

```csharp
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Where(u => !u.IsDeleted)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Where(u => !u.IsDeleted)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Where(u => !u.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _context.Users.Update(user);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(User user, CancellationToken cancellationToken = default)
    {
        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);
        return Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
```

## Testing Patterns

### Unit Test
```csharp
public class CreateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly Mock<ILogger<CreateUserCommandHandler>> _mockLogger;
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _mockRepository = new Mock<IUserRepository>();
        _mockLogger = new Mock<ILogger<CreateUserCommandHandler>>();
        _handler = new CreateUserCommandHandler(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesUser()
    {
        // Arrange
        var command = new CreateUserCommand("test@example.com", "John", "Doe");
        _mockRepository
            .Setup(r => r.GetByEmailAsync(command.Email, default))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<User>(), default), Times.Once);
        _mockRepository.Verify(r => r.SaveChangesAsync(default), Times.Once);
    }
}
```

## Remember

- **Security**: Never log sensitive data (passwords, tokens)
- **Performance**: Use `.AsNoTracking()` for read-only queries
- **Transactions**: Use transactions for multi-step operations
- **Cancellation**: Always pass and respect `CancellationToken`
- **Logging**: Log important operations with structured data
- **Documentation**: Add XML comments for public APIs
