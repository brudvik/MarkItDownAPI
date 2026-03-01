using MediatR;
using Microsoft.AspNetCore.Mvc;
using MarkItDownAPI.Application.Commands.ConvertFile;
using MarkItDownAPI.Application.Commands.ConvertUrl;
using MarkItDownAPI.Application.Queries.GetSupportedFormats;
using MarkItDownAPI.Application.Queries.HealthCheck;
using MarkItDownAPI.Api.Models;

namespace MarkItDownAPI.Api.Controllers;

/// <summary>
/// API for converting documents and URLs to Markdown using Microsoft's MarkItDown.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConvertController : ControllerBase
{
    private readonly IMediator _mediator;
    private const long MaxFileSize = 100 * 1024 * 1024; // 100 MB

    /// <summary>
    /// Initializes a new instance of the ConvertController.
    /// </summary>
    /// <param name="mediator">The MediatR mediator.</param>
    public ConvertController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Convert an uploaded file to Markdown.
    /// </summary>
    /// <param name="file">The file to convert (PDF, DOCX, PPTX, XLSX, images, etc.)</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Conversion result with Markdown content.</returns>
    /// <response code="200">File converted successfully.</response>
    /// <response code="400">Invalid request or unsupported file type.</response>
    /// <response code="500">Conversion error.</response>
    [HttpPost("file")]
    [RequestSizeLimit(MaxFileSize)]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ConversionResponse>> ConvertFile(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new ErrorResponse("No file provided"));
        }

        var command = new ConvertFileCommand
        {
            FileName = file.FileName,
            FileStream = file.OpenReadStream(),
            FileSize = file.Length
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode(500, new ErrorResponse(result.Error ?? "Conversion failed"));
        }

        return Ok(ConversionResponse.FromResult(result));
    }

    /// <summary>
    /// Convert a URL (webpage or YouTube video) to Markdown.
    /// </summary>
    /// <param name="request">URL conversion request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Conversion result with Markdown content.</returns>
    /// <response code="200">URL converted successfully.</response>
    /// <response code="400">Invalid URL format.</response>
    /// <response code="500">Conversion error.</response>
    [HttpPost("url")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ConversionResponse>> ConvertUrl(
        [FromBody] UrlConversionRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request?.Url))
        {
            return BadRequest(new ErrorResponse("URL is required"));
        }

        var command = new ConvertUrlCommand { Url = request.Url };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode(500, new ErrorResponse(result.Error ?? "Conversion failed"));
        }

        return Ok(ConversionResponse.FromResult(result));
    }

    /// <summary>
    /// Get list of supported file extensions and URL types.
    /// </summary>
    /// <returns>Supported formats information.</returns>
    /// <response code="200">Returns supported formats.</response>
    [HttpGet("supported-formats")]
    [ProducesResponseType(typeof(GetSupportedFormatsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetSupportedFormatsResponse>> GetSupportedFormats(
        CancellationToken cancellationToken)
    {
        var query = new GetSupportedFormatsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Health check endpoint to verify API and Python engine status.
    /// </summary>
    /// <returns>Health status information.</returns>
    /// <response code="200">API is healthy.</response>
    /// <response code="503">API is unhealthy.</response>
    [HttpGet("health")]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthCheckResponse>> Health(CancellationToken cancellationToken)
    {
        var query = new HealthCheckQuery();
        var result = await _mediator.Send(query, cancellationToken);

        if (result.Status != "Healthy")
        {
            return StatusCode(503, result);
        }

        return Ok(result);
    }
}
