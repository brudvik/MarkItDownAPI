namespace MarkItDownAPI.Application.Queries.GetSupportedFormats;

/// <summary>
/// Response containing the list of supported file formats.
/// </summary>
public class GetSupportedFormatsResponse
{
    /// <summary>
    /// Gets or sets the list of supported file extensions.
    /// </summary>
    public IReadOnlyList<string> Extensions { get; set; } = [];

    /// <summary>
    /// Gets or sets the list of supported URL types.
    /// </summary>
    public IReadOnlyList<string> UrlTypes { get; set; } = [];
}
