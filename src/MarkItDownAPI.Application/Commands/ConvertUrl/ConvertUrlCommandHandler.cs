using MediatR;
using Microsoft.Extensions.Logging;
using MarkItDownAPI.Application.Common.Interfaces;
using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.Application.Commands.ConvertUrl;

/// <summary>
/// Handler for the ConvertUrlCommand.
/// Processes URL conversion requests by delegating to the MarkItDown service.
/// </summary>
public class ConvertUrlCommandHandler : IRequestHandler<ConvertUrlCommand, ConversionResult>
{
    private readonly IMarkItDownService _markItDownService;
    private readonly ILogger<ConvertUrlCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the ConvertUrlCommandHandler.
    /// </summary>
    /// <param name="markItDownService">The MarkItDown conversion service.</param>
    /// <param name="logger">The logger instance.</param>
    public ConvertUrlCommandHandler(
        IMarkItDownService markItDownService,
        ILogger<ConvertUrlCommandHandler> logger)
    {
        _markItDownService = markItDownService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the URL conversion command.
    /// </summary>
    /// <param name="request">The conversion command containing the URL.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The conversion result with Markdown content or error information.</returns>
    public async Task<ConversionResult> Handle(ConvertUrlCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting URL conversion for {Url}", request.Url);

        try
        {
            var result = await _markItDownService.ConvertUrlAsync(request.Url, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Successfully converted URL {Url} in {ProcessingTime}ms",
                    request.Url,
                    result.ProcessingTimeMs);
            }
            else
            {
                _logger.LogWarning(
                    "URL conversion failed for {Url}: {Error}",
                    request.Url,
                    result.Error);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error converting URL {Url}", request.Url);
            return ConversionResult.Failure($"Unexpected error: {ex.Message}");
        }
    }
}
