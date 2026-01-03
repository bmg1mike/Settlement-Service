using PayHub.Reconciler.Api.Middlewares;

namespace PayHub.Reconciler.Api.Configuration;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder ConfigureMiddlewares(this IApplicationBuilder app)
    {
        var env = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();

        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<ExceptionHandlingMiddleware>()
           .UseHttpsRedirection()
           .UseRateLimiter()
           .UseAuthentication()
           .UseAuthorization();

        return app;
    }
}
