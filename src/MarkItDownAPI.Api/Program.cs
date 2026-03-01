using Serilog;
using Serilog.Events;
using MarkItDownAPI.Application;
using MarkItDownAPI.Infrastructure;
using MarkItDownAPI.Api.Middleware;
using Scalar.AspNetCore;

// Configure Serilog early to catch startup errors
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting MarkItDown API");

    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog from configuration
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithThreadId());

    // Add Application layer services (MediatR, FluentValidation)
    builder.Services.AddApplication();

    // Add Infrastructure layer services (Python engine, MarkItDown service)
    builder.Services.AddInfrastructure(builder.Configuration);

    // Add controllers
    builder.Services.AddControllers();

    // Configure OpenAPI with NSwag (auto-discovers XML documentation from assembly)
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddOpenApiDocument(config =>
    {
        config.Title = "MarkItDown API";
        config.Version = "v1";
        config.Description = "API for converting documents and URLs to Markdown using Microsoft's MarkItDown";
    });

    var app = builder.Build();

    // Configure the HTTP request pipeline
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    });

    // Global exception handling
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // Enable OpenAPI and Scalar
    app.UseOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "MarkItDown API";
        options.Theme = ScalarTheme.BluePlanet;
        options.OpenApiRoutePattern = "/swagger/{documentName}/swagger.json";
    });

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
