using MediatR;
using Microsoft.Extensions.Logging;
using MarkItDownAPI.Application.Common.Interfaces;

namespace MarkItDownAPI.Application.Queries.GetSupportedFormats;

/// <summary>
/// Handler for the GetSupportedFormatsQuery.
/// Returns the list of supported file formats and URL types.
/// </summary>
public class GetSupportedFormatsQueryHandler : IRequestHandler<GetSupportedFormatsQuery, GetSupportedFormatsResponse>
{
    private readonly IMarkItDownService _markItDownService;
    private readonly ILogger<GetSupportedFormatsQueryHandler> _logger;

    private static readonly string[] SupportedUrlTypes =
    [
        "HTTP/HTTPS webpages",
        "YouTube videos"
    ];

    /// <summary>
    /// Initializes a new instance of the GetSupportedFormatsQueryHandler.
    /// </summary>
    /// <param name="markItDownService">The MarkItDown conversion service.</param>
    /// <param name="logger">The logger instance.</param>
    public GetSupportedFormatsQueryHandler(
        IMarkItDownService markItDownService,
        ILogger<GetSupportedFormatsQueryHandler> logger)
    {
        _markItDownService = markItDownService;
        _logger = logger;
    }

    /// <summary>
    /// Handles the query to retrieve supported formats.
    /// </summary>
    /// <param name="request">The query request.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The list of supported formats.</returns>
    public Task<GetSupportedFormatsResponse> Handle(
        GetSupportedFormatsQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Retrieving supported formats");

        var extensions = _markItDownService.GetSupportedExtensions();

        var response = new GetSupportedFormatsResponse
        {
            Extensions = extensions,
            UrlTypes = SupportedUrlTypes
        };

        _logger.LogDebug("Returning {ExtensionCount} supported extensions", extensions.Count);

        return Task.FromResult(response);
    }
}
