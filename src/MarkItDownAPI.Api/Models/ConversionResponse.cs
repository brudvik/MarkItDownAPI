using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.Api.Models;

/// <summary>
/// Response model for successful file or URL conversion.
/// </summary>
public class ConversionResponse
{
    /// <summary>
    /// Gets or sets the converted Markdown content.
    /// </summary>
    public string Markdown { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the extracted document title, if available.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the processing time in milliseconds.
    /// </summary>
    public long ProcessingTimeMs { get; set; }

    /// <summary>
    /// Creates a ConversionResponse from a ConversionResult entity.
    /// </summary>
    /// <param name="result">The conversion result.</param>
    /// <returns>The response model.</returns>
    public static ConversionResponse FromResult(ConversionResult result)
    {
        return new ConversionResponse
        {
            Markdown = result.Markdown,
            Title = result.Title,
            ProcessingTimeMs = result.ProcessingTimeMs
        };
    }
}
