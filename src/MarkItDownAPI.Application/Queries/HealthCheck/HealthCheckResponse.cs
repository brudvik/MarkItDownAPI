namespace MarkItDownAPI.Application.Queries.HealthCheck;

/// <summary>
/// Response containing the health status of the API and its dependencies.
/// </summary>
public class HealthCheckResponse
{
    /// <summary>
    /// Gets or sets the overall health status.
    /// </summary>
    public string Status { get; set; } = "Healthy";

    /// <summary>
    /// Gets or sets a value indicating whether the Python engine is initialized.
    /// </summary>
    public bool PythonEngineInitialized { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the MarkItDown library is available.
    /// </summary>
    public bool MarkItDownAvailable { get; set; }

    /// <summary>
    /// Gets or sets the Python version.
    /// </summary>
    public string? PythonVersion { get; set; }

    /// <summary>
    /// Gets or sets the MarkItDown library version.
    /// </summary>
    public string? MarkItDownVersion { get; set; }

    /// <summary>
    /// Gets or sets the timestamp of the health check.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets an error message if the health check fails.
    /// </summary>
    public string? ErrorMessage { get; set; }
}
