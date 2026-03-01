using MediatR;
using Microsoft.Extensions.Logging;
using MarkItDownAPI.Application.Common.Interfaces;
using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.Application.Commands.ConvertFile;

/// <summary>
/// Handler for the ConvertFileCommand.
/// Processes file conversion requests by delegating to the MarkItDown service.
/// </summary>
public class ConvertFileCommandHandler : IRequestHandler<ConvertFileCommand, ConversionResult>
{
    private readonly IMarkItDownService _markItDownService;
    private readonly ILogger<ConvertFileCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the ConvertFileCommandHandler.
    /// </summary>
    /// <param name="markItDownService">The MarkItDown conversion service.</param>
    /// <param name="logger">The logger instance.</param>
    public ConvertFileCommandHandler(
        IMarkItDownService markItDownService,
        ILogger<ConvertFileCommandHandler> logger)
    {
        _markItDownService = markItDownService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the file conversion command.
    /// </summary>
    /// <param name="request">The conversion command containing file data.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The conversion result with Markdown content or error information.</returns>
    public async Task<ConversionResult> Handle(ConvertFileCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting file conversion for {FileName} with size {FileSize} bytes",
            request.FileName,
            request.FileSize);

        try
        {
            var result = await _markItDownService.ConvertStreamAsync(
                request.FileStream,
                request.FileName,
                cancellationToken);

            // Create a new result with additional metadata
            var enrichedResult = result with
            {
                OriginalFileName = request.FileName,
                FileSizeBytes = request.FileSize
            };

            if (enrichedResult.IsSuccess)
            {
                _logger.LogInformation(
                    "Successfully converted {FileName} in {ProcessingTime}ms",
                    request.FileName,
                    enrichedResult.ProcessingTimeMs);
            }
            else
            {
                _logger.LogWarning(
                    "Conversion failed for {FileName}: {Error}",
                    request.FileName,
                    enrichedResult.Error);
            }

            return enrichedResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error converting file {FileName}", request.FileName);
            return ConversionResult.Failure($"Unexpected error: {ex.Message}");
        }
    }
}
