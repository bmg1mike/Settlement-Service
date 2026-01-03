using PayHub.Reconciler.Api.Endpoints;
using PayHub.Reconciler.Api.Middlewares;
using PayHub.Reconciler.Api.Configuration;
using PayHub.Reconciler.Api.Extensions;
using PayHub.Reconciler.Infrastructure.Persistence;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Prometheus;
using Serilog;
using System.IO.Compression;
using System.Threading.RateLimiting;
using Asp.Versioning;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .Enrich.FromLogContext()
    .CreateLogger();

try
{
    Log.Information("Starting PayHub.Reconciler API");

    var builder = WebApplication.CreateBuilder(args);

    // Add Serilog
    builder.Host.UseSerilog();

    // Add services to the container
    builder.Services
        .AddEndpointsApiExplorer()
        .AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "PayHub.Reconciler API",
                Version = "v1",
                Description = "A microservice following Clean Architecture principles",
                Contact = new OpenApiContact
                {
                    Name = "PayHub",
                    Email = "support@company.com"
                }
            });

            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // Add correlation ID header
            options.OperationFilter<CorrelationIdHeaderOperationFilter>();

            // Add JWT Bearer authentication to Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

    // Add AutoMapper
    builder.Services.AddAutoMapper(typeof(Program));

    // Add HttpClient with Polly resilience policies
    builder.Services.AddHttpClient("ResilientHttpClient")
        .AddPolicyHandler(PollyPolicies.GetCombinedPolicy());

    // Configure CORS
    var corsConfig = builder.Configuration.GetSection("Cors");
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.WithOrigins(corsConfig.GetSection("AllowedOrigins").Get<string[]>() ?? new[] { "*" })
                .AllowAnyHeader()
                .AllowAnyMethod();

            if (corsConfig.GetValue<bool>("AllowCredentials"))
                policy.AllowCredentials();
        });
    });

    // Add Rate Limiting
    builder.Services.AddCustomRateLimiting();

    // Add Response Compression
    builder.Services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
        options.Providers.Add<BrotliCompressionProvider>();
        options.Providers.Add<GzipCompressionProvider>();
    });

    builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
    {
        options.Level = System.IO.Compression.CompressionLevel.Fastest;
    });

    builder.Services.Configure<GzipCompressionProviderOptions>(options =>
    {
        options.Level = System.IO.Compression.CompressionLevel.Optimal;
    });

    // Add Output Caching
    builder.Services.AddOutputCache(options =>
    {
        options.AddBasePolicy(builder => builder.Expire(TimeSpan.FromSeconds(10)));
        options.AddPolicy("UserCache", builder => builder.Expire(TimeSpan.FromMinutes(5)));
    });

    // Add OpenTelemetry Tracing
    builder.Services.AddOpenTelemetry()
        .ConfigureResource(resource => resource
            .AddService(
                serviceName: builder.Configuration.GetValue<string>("ServiceName") ?? "PayHub.Reconciler.Api",
                serviceVersion: "1.0.0"))
        .WithTracing(tracing => tracing
            .AddAspNetCoreInstrumentation(options =>
            {
                options.RecordException = true;
                options.Filter = (httpContext) =>
                {
                    // Don't trace health checks and metrics endpoints
                    var path = httpContext.Request.Path.Value?.ToLower() ?? "";
                    return !path.Contains("/health") && !path.Contains("/metrics");
                };
            })
            .AddHttpClientInstrumentation(options =>
            {
                options.RecordException = true;
            })
            .AddEntityFrameworkCoreInstrumentation(options =>
            {
                options.SetDbStatementForText = true;
                options.SetDbStatementForStoredProcedure = true;
            })
            .AddSource("PayHub.Reconciler.*")
            .AddConsoleExporter() // For development
            .AddOtlpExporter(options => // For production (Jaeger, Zipkin, etc.)
            {
                options.Endpoint = new Uri(
                    builder.Configuration.GetValue<string>("OpenTelemetry:OtlpEndpoint") 
                    ?? "http://localhost:4317");
            }));

    // Add Monitoring
    builder.Services.AddMonitoring(builder.Configuration);

    // Add Prometheus metrics
    builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

    // Register services from other layers
    builder.Services
        .RegisterApiServices(builder.Configuration)
        .RegisterApplicationServices(builder.Configuration)
        .RegisterInfrastructureServices(builder.Configuration);

    var app = builder.Build();

    // Configure middleware pipeline
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "PayHub.Reconciler API v1");
            options.RoutePrefix = string.Empty; // Serve Swagger UI at root
        });
    }

    // Add correlation ID tracking
    app.UseMiddleware<CorrelationIdMiddleware>();

    // Add request logging
    app.Use(async (context, next) =>
    {
        var correlationId = context.Items["CorrelationId"];
        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next();
        }
    });

    // Exception handling middleware
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    app.UseHttpsRedirection();

    // CORS must be before authentication/authorization
    app.UseCors();

    // Enable response compression
    app.UseResponseCompression();

    // Enable output caching
    app.UseOutputCache();

    // Prometheus metrics
    app.UseMetricServer();
    app.UseHttpMetrics();
    app.UseCustomMetrics();

    // Rate limiting
    app.UseRateLimiter();

    app.UseAuthentication();
    app.UseAuthorization();

    // Health checks endpoints
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
        AllowCachingResponses = false
    });

    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
        AllowCachingResponses = false
    });

    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = _ => false,
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
        AllowCachingResponses = false
    });

    // Prometheus metrics endpoint
    app.MapMetrics();

    // Map versioned endpoints
    var versionSet = app.NewApiVersionSet()
        .HasApiVersion(new ApiVersion(1, 0))
        .HasApiVersion(new ApiVersion(2, 0))
        .ReportApiVersions()
        .Build();

    var versioned = app.NewVersionedApi();
    versioned.MapUserV1Endpoints();
    versioned.MapUserV2Endpoints();

    // Legacy non-versioned endpoints (deprecated)
    app.MapUserEndpoints();

    Log.Information("Starting web server...");
    app.Run();
    Log.Information("Web server stopped");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

/// <summary>
/// Adds correlation ID header to Swagger documentation
/// </summary>
public class CorrelationIdHeaderOperationFilter : Swashbuckle.AspNetCore.SwaggerGen.IOperationFilter
{
    public void Apply(Microsoft.OpenApi.Models.OpenApiOperation operation, Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
    {
        operation.Parameters ??= new List<Microsoft.OpenApi.Models.OpenApiParameter>();

        operation.Parameters.Add(new Microsoft.OpenApi.Models.OpenApiParameter
        {
            Name = "X-Correlation-ID",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Correlation ID for request tracking",
            Required = false,
            Schema = new Microsoft.OpenApi.Models.OpenApiSchema
            {
                Type = "string"
            }
        });
    }
}

// Make Program accessible for integration tests
public partial class Program { }
