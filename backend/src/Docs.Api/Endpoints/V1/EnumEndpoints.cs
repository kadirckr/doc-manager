using Docs.Api.Common;
using Docs.Application.BuildingBlocks;
using Docs.Application.UseCases.GetEnums;

namespace Docs.Api.Endpoints.V1;

/// <summary>
/// Minimal API endpoint that exposes the dropdown option lists.
/// </summary>
public static class EnumEndpoints
{
    public static IEndpointRouteBuilder MapEnumEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/v1/enums", async (IDispatcher dispatcher, CancellationToken ct) =>
            {
                ErrorOr.ErrorOr<GetEnumsResult> result =
                    await dispatcher.DispatchAsync<GetEnumsRequest, GetEnumsResult>(new GetEnumsRequest(), ct);

                return result.ToApiResult();
            })
            .WithTags("Enums")
            .WithName("GetEnums")
            .WithSummary("Returns the document type and status options (value + Turkish label) for dropdowns.");

        return routes;
    }
}
