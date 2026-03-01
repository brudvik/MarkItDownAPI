namespace MarkItDownAPI.Api.Models;

/// <summary>
/// Response model for validation errors with field-specific details.
/// </summary>
public class ValidationErrorResponse : ErrorResponse
{
    /// <summary>
    /// Initializes a new instance of ValidationErrorResponse.
    /// </summary>
    public ValidationErrorResponse() : base("Validation failed")
    {
    }

    /// <summary>
    /// Gets or sets the validation errors by field.
    /// </summary>
    public Dictionary<string, string[]> ValidationErrors { get; set; } = new();
}
