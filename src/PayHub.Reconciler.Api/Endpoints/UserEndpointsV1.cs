using Asp.Versioning.Builder;
using PayHub.Reconciler.Application.Commands.Users;
using PayHub.Reconciler.Application.Queries.Users;
using PayHub.Reconciler.Application.Dtos;

namespace PayHub.Reconciler.Api.Endpoints;

/// <summary>
/// API endpoints for User management - Version 1
/// </summary>
public static class UserEndpointsV1
{
    public static RouteGroupBuilder MapUserV1Endpoints(this IVersionedEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v{version:apiVersion}/users")
            .HasApiVersion(1.0)
            .WithTags("Users V1")
            .WithOpenApi();

        group.MapGet("/", GetAllUsersV1)
            .WithName("GetAllUsersV1")
            .WithSummary("Get all users (V1)")
            .CacheOutput("UserCache")
            .Produces<IEnumerable<User>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetUserByIdV1)
            .WithName("GetUserByIdV1")
            .WithSummary("Get user by ID (V1)")
            .CacheOutput(builder => builder.Expire(TimeSpan.FromMinutes(10)).SetVaryByRouteValue("id"))
            .Produces<User>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateUserV1)
            .WithName("CreateUserV1")
            .WithSummary("Create a new user (V1)")
            .Produces<User>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:guid}", DeleteUserV1)
            .WithName("DeleteUserV1")
            .WithSummary("Delete a user (V1)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return group;
    }

    private static async Task<IResult> GetAllUsersV1(IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("[V1] Getting all users");
        var query = new GetAllUsersQuery();
        var result = await mediator.Send(query);
        
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.BadRequest(new { Error = result.Error });
    }

    private static async Task<IResult> GetUserByIdV1(Guid id, IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("[V1] Getting user with ID: {UserId}", id);
        var query = new GetUserByIdQuery(id);
        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            logger.LogWarning("[V1] User with ID {UserId} not found", id);
            return Results.NotFound(new { Error = result.Error });
        }

        return Results.Ok(result.Value);
    }

    private static async Task<IResult> CreateUserV1(CreateUserDto dto, IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("[V1] Creating new user: {Email}", dto.Email);
        var command = new CreateUserCommand(dto.Name, dto.Email);
        var result = await mediator.Send(command);
        
        if (result.IsFailure)
        {
            logger.LogWarning("[V1] Failed to create user: {Error}", result.Error);
            return Results.BadRequest(new { Error = result.Error, Errors = result.Errors });
        }

        logger.LogInformation("[V1] User created successfully with ID: {UserId}", result.Value!.Id);
        return Results.Created($"/api/v1/users/{result.Value.Id}", result.Value);
    }

    private static async Task<IResult> DeleteUserV1(Guid id, IMediator mediator, ILogger<Program> logger)
    {
        logger.LogInformation("[V1] Deleting user with ID: {UserId}", id);
        var command = new DeleteUserCommand(id);
        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            logger.LogWarning("[V1] User with ID {UserId} not found for deletion", id);
            return Results.NotFound(new { Error = result.Error });
        }

        logger.LogInformation("[V1] User with ID {UserId} deleted successfully", id);
        return Results.NoContent();
    }
}
