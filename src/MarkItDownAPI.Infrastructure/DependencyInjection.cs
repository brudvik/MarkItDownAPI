using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MarkItDownAPI.Application.Common.Interfaces;
using MarkItDownAPI.Infrastructure.Python;

namespace MarkItDownAPI.Infrastructure;

/// <summary>
/// Extension methods for registering Infrastructure layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Infrastructure layer services to the dependency injection container.
    /// Registers Python engine and MarkItDown services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configure Python settings
        services.Configure<PythonSettings>(
            configuration.GetSection(PythonSettings.SectionName));

        // Register Python engine as singleton (one engine per application)
        services.AddSingleton<PythonEngineService>();

        // Register MarkItDown service
        services.AddScoped<IMarkItDownService, MarkItDownService>();

        return services;
    }
}
