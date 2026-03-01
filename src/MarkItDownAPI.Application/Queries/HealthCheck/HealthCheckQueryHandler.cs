using MediatR;
using Microsoft.Extensions.Logging;
using MarkItDownAPI.Application.Common.Interfaces;

namespace MarkItDownAPI.Application.Queries.HealthCheck;

/// <summary>
/// Handler for the HealthCheckQuery.
/// Performs a health check of the API and its Python dependencies.
/// </summary>
public class HealthCheckQueryHandler : IRequestHandler<HealthCheckQuery, HealthCheckResponse>
{
    private readonly IMarkItDownService _markItDownService;
    private readonly ILogger<HealthCheckQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the HealthCheckQueryHandler.
    /// </summary>
    /// <param name="markItDownService">The MarkItDown conversion service.</param>
    /// <param name="logger">The logger instance.</param>
    public HealthCheckQueryHandler(
        IMarkItDownService markItDownService,
        ILogger<HealthCheckQueryHandler> logger)
    {
        _markItDownService = markItDownService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the health check query.
    /// </summary>
    /// <param name="request">The query request.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The health check response with status information.</returns>
    public async Task<HealthCheckResponse> Handle(
        HealthCheckQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Performing health check");

        var response = new HealthCheckResponse();

        try
        {
            var healthInfo = await _markItDownService.GetHealthInfoAsync(cancellationToken);

            response.PythonEngineInitialized = healthInfo.PythonEngineInitialized;
            response.MarkItDownAvailable = healthInfo.MarkItDownAvailable;
            response.PythonVersion = healthInfo.PythonVersion;
            response.MarkItDownVersion = healthInfo.MarkItDownVersion;

            if (!healthInfo.PythonEngineInitialized || !healthInfo.MarkItDownAvailable)
            {
                response.Status = "Unhealthy";
                response.ErrorMessage = healthInfo.ErrorMessage;
                _logger.LogWarning("Health check failed: {ErrorMessage}", healthInfo.ErrorMessage);
            }
            else
            {
                _logger.LogDebug(
                    "Health check passed. Python: {PythonVersion}, MarkItDown: {MarkItDownVersion}",
                    healthInfo.PythonVersion,
                    healthInfo.MarkItDownVersion);
            }
        }
        catch (Exception ex)
        {
            response.Status = "Unhealthy";
            response.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Health check failed with exception");
        }

        return response;
    }
}
