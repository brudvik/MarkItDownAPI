using MediatR;

namespace MarkItDownAPI.Application.Queries.GetSupportedFormats;

/// <summary>
/// Query to retrieve the list of supported file formats.
/// </summary>
public class GetSupportedFormatsQuery : IRequest<GetSupportedFormatsResponse>
{
}
