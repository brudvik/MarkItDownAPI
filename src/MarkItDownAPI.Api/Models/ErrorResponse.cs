namespace MarkItDownAPI.Api.Models;

/// <summary>
/// Response model for error responses.
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Initializes a new instance of the ErrorResponse.
    /// </summary>
    /// <param name="error">The error message.</param>
    public ErrorResponse(string error)
    {
        Error = error;
    }

    /// <summary>
    /// Gets or sets the error message.
    /// </summary>
    public string Error { get; set; }

    /// <summary>
    /// Gets or sets the timestamp of the error.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
