using MediatR;
using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.Application.Commands.ConvertFile;

/// <summary>
/// Command to convert an uploaded file to Markdown format.
/// </summary>
public class ConvertFileCommand : IRequest<ConversionResult>
{
    /// <summary>
    /// Gets or sets the file stream to convert.
    /// </summary>
    public required Stream FileStream { get; set; }

    /// <summary>
    /// Gets or sets the original file name with extension.
    /// </summary>
    public required string FileName { get; set; }

    /// <summary>
    /// Gets or sets the file size in bytes.
    /// </summary>
    public long FileSize { get; set; }
}
