namespace MarkItDownAPI.Domain.Entities;

/// <summary>
/// Represents the result of a document conversion operation.
/// </summary>
public record ConversionResult
{
    /// <summary>
    /// Gets whether the conversion was successful.
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Gets the converted Markdown content.
    /// </summary>
    public string Markdown { get; init; } = string.Empty;

    /// <summary>
    /// Gets the document title extracted from the source.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// Gets the error message if conversion failed.
    /// </summary>
    public string? Error { get; init; }

    /// <summary>
    /// Gets the processing time in milliseconds.
    /// </summary>
    public long ProcessingTimeMs { get; init; }

    /// <summary>
    /// Gets the original file name.
    /// </summary>
    public string? OriginalFileName { get; init; }

    /// <summary>
    /// Gets the file size in bytes.
    /// </summary>
    public long? FileSizeBytes { get; init; }

    /// <summary>
    /// Creates a successful conversion result.
    /// </summary>
    /// <param name="markdown">The converted Markdown content.</param>
    /// <param name="title">The document title.</param>
    /// <param name="processingTimeMs">Processing time in milliseconds.</param>
    /// <returns>A successful ConversionResult instance.</returns>
    public static ConversionResult Success(string markdown, string? title = null, long processingTimeMs = 0)
    {
        return new ConversionResult
        {
            IsSuccess = true,
            Markdown = markdown,
            Title = title,
            ProcessingTimeMs = processingTimeMs
        };
    }

    /// <summary>
    /// Creates a failed conversion result.
    /// </summary>
    /// <param name="error">The error message.</param>
    /// <param name="processingTimeMs">Processing time in milliseconds.</param>
    /// <returns>A failed ConversionResult instance.</returns>
    public static ConversionResult Failure(string error, long processingTimeMs = 0)
    {
        return new ConversionResult
        {
            IsSuccess = false,
            Error = error,
            ProcessingTimeMs = processingTimeMs
        };
    }
}
