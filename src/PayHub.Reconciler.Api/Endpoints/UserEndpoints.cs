using PayHub.Reconciler.Application.Commands.Users;
using PayHub.Reconciler.Application.Queries.Users;
using PayHub.Reconciler.Application.Dtos;

namespace PayHub.Reconciler.Api.Endpoints;

/// <summary>
/// API endpoints for User management
/// </summary>
public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .WithOpenApi();

        group.MapGet("/", GetAllUsers)
            .WithName("GetAllUsers")
            .WithSummary("Get all users")
            .CacheOutput("UserCache")
            .Produces<IEnumerable<User>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetUserById)
            .WithName("GetUserById")
            .WithSummary("Get user by ID")
            .CacheOutput(builder => builder.Expire(TimeSpan.FromMinutes(10)).SetVaryByRouteValue("id"))
            .Produces<User>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateUser)
            .WithName("CreateUser")
            .WithSummary("Create a new user")
            .Produces<User>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:guid}", DeleteUser)
            .WithName("DeleteUser")
            .WithSummary("Delete a user")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetAllUsers(IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("Getting all users");
        var query = new GetAllUsersQuery();
        var result = await mediator.Send(query);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.BadRequest(new { Error = result.Error });
    }

    private static async Task<IResult> GetUserById(Guid id, IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("Getting user with ID: {UserId}", id);
        var query = new GetUserByIdQuery(id);
        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            logger.LogWarning("User with ID {UserId} not found", id);
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Value);
    }

    private static async Task<IResult> CreateUser(CreateUserDto dto, IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("Creating new user: {Email}", dto.Email);
        var command = new CreateUserCommand(dto.Name, dto.Email);
        var result = await mediator.Send(command);
        
        if (result.IsFailure)
        {
            logger.LogWarning("Failed to create user: {Error}", result.Error);
            return Results.BadRequest(new { Error = result.Error, Errors = result.Errors });
        }

        logger.LogInformation("User created successfully with ID: {UserId}", result.Value!.Id);
        return Results.Created($"/api/users/{result.Value.Id}", result.Value);
    }

    private static async Task<IResult> DeleteUser(Guid id, IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("Deleting user with ID: {UserId}", id);
        var command = new DeleteUserCommand(id);
        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            logger.LogWarning("User with ID {UserId} not found for deletion", id);
            return Results.NotFound(new { Error = result.Error });
        }

        logger.LogInformation("User with ID {UserId} deleted successfully", id);
        return Results.NoContent();
    }
}
