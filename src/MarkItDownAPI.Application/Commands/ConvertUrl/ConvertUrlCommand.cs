using MediatR;
using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.Application.Commands.ConvertUrl;

/// <summary>
/// Command to convert a URL (webpage or YouTube video) to Markdown format.
/// </summary>
public class ConvertUrlCommand : IRequest<ConversionResult>
{
    /// <summary>
    /// Gets or sets the URL to convert.
    /// </summary>
    public required string Url { get; set; }
}
