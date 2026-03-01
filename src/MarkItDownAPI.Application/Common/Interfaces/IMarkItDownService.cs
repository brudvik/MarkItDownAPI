using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.Application.Common.Interfaces;

/// <summary>
/// Interface for the MarkItDown conversion service.
/// Implemented by the Infrastructure layer using Python.NET.
/// </summary>
public interface IMarkItDownService
{
    /// <summary>
    /// Converts a file to Markdown format.
    /// </summary>
    /// <param name="filePath">The absolute path to the file to convert.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The conversion result containing Markdown content or error information.</returns>
    Task<ConversionResult> ConvertFileAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Converts a stream to Markdown format.
    /// </summary>
    /// <param name="stream">The file stream to convert.</param>
    /// <param name="fileName">The original file name with extension.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The conversion result containing Markdown content or error information.</returns>
    Task<ConversionResult> ConvertStreamAsync(Stream stream, string fileName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Converts a URL (webpage or YouTube video) to Markdown format.
    /// </summary>
    /// <param name="url">The URL to convert.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The conversion result containing Markdown content or error information.</returns>
    Task<ConversionResult> ConvertUrlAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the list of supported file extensions.
    /// </summary>
    /// <returns>A read-only list of supported file extensions.</returns>
    IReadOnlyList<string> GetSupportedExtensions();

    /// <summary>
    /// Gets health information about the Python engine and MarkItDown library.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>Health information about the service.</returns>
    Task<HealthInfo> GetHealthInfoAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Health information about the MarkItDown service.
/// </summary>
/// <param name="PythonEngineInitialized">Whether the Python engine is initialized.</param>
/// <param name="MarkItDownAvailable">Whether the MarkItDown library is available.</param>
/// <param name="PythonVersion">The Python version.</param>
/// <param name="MarkItDownVersion">The MarkItDown library version.</param>
/// <param name="ErrorMessage">Error message if health check fails.</param>
public record HealthInfo(
    bool PythonEngineInitialized,
    bool MarkItDownAvailable,
    string? PythonVersion,
    string? MarkItDownVersion,
    string? ErrorMessage);
