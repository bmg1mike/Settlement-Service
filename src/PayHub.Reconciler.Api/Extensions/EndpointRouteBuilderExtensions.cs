using Microsoft.AspNetCore.Mvc;
using MediatR;
using PayHub.Reconciler.Domain.Entities;
using PayHub.Reconciler.Application.Commands.Users;
using PayHub.Reconciler.Application.Queries.Users;
using Asp.Versioning;
using Microsoft.AspNetCore.Http.HttpResults;

namespace PayHub.Reconciler.Api.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet()
            .HasApiVersion(new Asp.Versioning.ApiVersion(1, 0))
            .ReportApiVersions()
            .Build();

        var apiGroup = app.MapGroup("/api/v{version:apiVersion}")
            .WithTags("API V1")
            .WithOpenApi()
            .WithApiVersionSet(versionSet)
            .HasApiVersion(new Asp.Versioning.ApiVersion(1, 0));

        apiGroup.MapUser();
        return app;
    }

    private static IEndpointRouteBuilder MapUser(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/users")
            .WithTags("Users")
            .WithOpenApi();

        group.MapPost("/", async (
            CreateUserCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            
            if (result.IsFailure)
                return Results.BadRequest(new { error = result.Error });
            
            return Results.Created($"/api/v1/users/{result.Value!.Id}", result.Value);
        })
        .RequireAuthorization()
        .WithName("CreateUser")
        .WithSummary("Creates a new user")
        .WithDescription("Creates a new user with the provided details")
        .Produces<User>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        return builder;
    }
}
