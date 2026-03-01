namespace MarkItDownAPI.Api.Models;

/// <summary>
/// Request model for URL conversion.
/// </summary>
public class UrlConversionRequest
{
    /// <summary>
    /// Gets or sets the URL to convert (webpage or YouTube video URL).
    /// </summary>
    public string Url { get; set; } = string.Empty;
}
