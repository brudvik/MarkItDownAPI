using MediatR;

namespace MarkItDownAPI.Application.Queries.HealthCheck;

/// <summary>
/// Query to check the health status of the API and its dependencies.
/// </summary>
public class HealthCheckQuery : IRequest<HealthCheckResponse>
{
}
