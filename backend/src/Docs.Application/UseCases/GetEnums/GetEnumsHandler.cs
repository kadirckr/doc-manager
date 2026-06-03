using Docs.Application.BuildingBlocks;
using Docs.Domain.Enums;
using ErrorOr;

namespace Docs.Application.UseCases.GetEnums;

/// <summary>Returns document type and status options with Turkish display labels for the UI dropdowns.</summary>
internal sealed class GetEnumsHandler : RequestHandlerBase<GetEnumsRequest, GetEnumsResult>
{
    private static readonly IReadOnlyList<EnumOption> TypeOptions =
    [
        new((int)DocumentType.Contract, "Sözleşme"),
        new((int)DocumentType.Quote, "Teklif"),
        new((int)DocumentType.Invoice, "Fatura"),
    ];

    private static readonly IReadOnlyList<EnumOption> StatusOptions =
    [
        new((int)DocumentStatus.InProgress, "Devam Ediyor"),
        new((int)DocumentStatus.Completed, "Tamamlandı"),
        new((int)DocumentStatus.Other, "Diğer"),
    ];

    /// <inheritdoc />
    protected override Task<ErrorOr<GetEnumsResult>> ExecuteAsync(GetEnumsRequest request, CancellationToken ct)
    {
        ErrorOr<GetEnumsResult> result = new GetEnumsResult(TypeOptions, StatusOptions);
        return Task.FromResult(result);
    }
}
