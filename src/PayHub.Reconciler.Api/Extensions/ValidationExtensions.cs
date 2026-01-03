using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace PayHub.Reconciler.Api.Extensions;

public static class ValidationExtensions
{
    public static ProblemDetails ToProblemDetails(this ValidationResult validationResult, string instance = "")
    {
        var problemDetails = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest,
            Instance = instance
        };

        var errors = validationResult.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        problemDetails.Extensions["errors"] = errors;

        return problemDetails;
    }

    public static async Task<IResult> ValidateAndThenAsync<TRequest>(
        this TRequest request,
        FluentValidation.IValidator<TRequest> validator,
        Func<TRequest, Task<IResult>> onValid)
    {
        var validationResult = await validator.ValidateAsync(request);
        
        if (!validationResult.IsValid)
        {
            var problemDetails = validationResult.ToProblemDetails();
            return Results.BadRequest(problemDetails);
        }

        return await onValid(request);
    }
}
