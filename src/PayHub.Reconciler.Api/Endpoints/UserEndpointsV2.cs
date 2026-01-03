using Asp.Versioning.Builder;
using PayHub.Reconciler.Application.Commands.Users;
using PayHub.Reconciler.Application.Queries.Users;
using PayHub.Reconciler.Application.Dtos;

namespace PayHub.Reconciler.Api.Endpoints;

/// <summary>
/// API endpoints for User management - Version 2
/// Enhanced with additional metadata and improved response formatting
/// </summary>
public static class UserEndpointsV2
{
    public static RouteGroupBuilder MapUserV2Endpoints(this IVersionedEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/users")
            .HasApiVersion(2.0)
            .WithTags("Users V2")
            .WithOpenApi();

        group.MapGet("/", GetAllUsersV2)
            .WithName("GetAllUsersV2")
            .WithSummary("Get all users with metadata (V2)")
            .CacheOutput("UserCache")
            .Produces<UserListResponseV2>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetUserByIdV2)
            .WithName("GetUserByIdV2")
            .WithSummary("Get user by ID with enhanced details (V2)")
            .CacheOutput(builder => builder.Expire(TimeSpan.FromMinutes(10)).SetVaryByRouteValue("id"))
            .Produces<UserResponseV2>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateUserV2)
            .WithName("CreateUserV2")
            .WithSummary("Create a new user (V2)")
            .Produces<UserResponseV2>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:guid}", DeleteUserV2)
            .WithName("DeleteUserV2")
            .WithSummary("Delete a user (V2)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return group;
    }

    private static async Task<IResult> GetAllUsersV2(IMediator mediator, ILogger<Program> logger, HttpContext context)
    {
        logger.LogInformation("[V2] Getting all users with metadata");
        var query = new GetAllUsersQuery();
        var result = await mediator.Send(query);
        
        if (result.IsFailure)
        {
            return Results.BadRequest(new { Error = result.Error });
        }

        var response = new UserListResponseV2
        {
            Data = result.Value!,
            Count = result.Value!.Count(),
            Version = "2.0",
            Timestamp = DateTime.UtcNow,
            RequestId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString()
        };

        return Results.Ok(response);
    }

    private static async Task<IResult> GetUserByIdV2(Guid id, IMediator mediator, ILogger<Program> logger, HttpContext context)
    {
        logger.LogInformation("[V2] Getting user with ID: {UserId}", id);
        var query = new GetUserByIdQuery(id);
        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            logger.LogWarning("[V2] User with ID {UserId} not found", id);
            return Results.NotFound(new { Error = result.Error });
        }

        var response = new UserResponseV2
        {
            Data = result.Value!,
            Version = "2.0",
            Timestamp = DateTime.UtcNow,
            RequestId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString()
        };

        return Results.Ok(response);
    }

    private static async Task<IResult> CreateUserV2(CreateUserDto dto, IMediator mediator, ILogger<Program> logger, HttpContext context)
    {
        logger.LogInformation("[V2] Creating new user: {Email}", dto.Email);
        var command = new CreateUserCommand(dto.Name, dto.Email);
        var result = await mediator.Send(command);
        
        if (result.IsFailure)
        {
            logger.LogWarning("[V2] Failed to create user: {Error}", result.Error);
            return Results.BadRequest(new { Error = result.Error, Errors = result.Errors });
        }

        var response = new UserResponseV2
        {
            Data = result.Value!,
            Version = "2.0",
            Timestamp = DateTime.UtcNow,
            RequestId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString()
        };

        logger.LogInformation("[V2] User created successfully with ID: {UserId}", result.Value!.Id);
        return Results.Created($"/api/v2/users/{result.Value.Id}", response);
    }

    private static async Task<IResult> DeleteUserV2(Guid id, IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("[V2] Deleting user with ID: {UserId}", id);
        var command = new DeleteUserCommand(id);
        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            logger.LogWarning("[V2] User with ID {UserId} not found for deletion", id);
            return Results.NotFound(new { Error = result.Error });
        }

        logger.LogInformation("[V2] User with ID {UserId} deleted successfully", id);
        return Results.NoContent();
    }
}

/// <summary>
/// Enhanced response wrapper for V2 endpoints
/// </summary>
public record UserResponseV2
{
    public User? Data { get; init; }
    public string Version { get; init; } = "2.0";
    public DateTime Timestamp { get; init; }
    public string RequestId { get; init; } = string.Empty;
}

/// <summary>
/// Enhanced list response wrapper for V2 endpoints
/// </summary>
public record UserListResponseV2
{
    public IEnumerable<User> Data { get; init; } = Enumerable.Empty<User>();
    public int Count { get; init; }
    public string Version { get; init; } = "2.0";
    public DateTime Timestamp { get; init; }
    public string RequestId { get; init; } = string.Empty;
}
