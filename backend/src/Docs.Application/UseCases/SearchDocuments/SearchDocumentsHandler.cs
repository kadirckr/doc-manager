using Docs.Application.BuildingBlocks;
using Docs.Application.Documents;
using Docs.Application.Repositories;
using ErrorOr;

namespace Docs.Application.UseCases.SearchDocuments;

/// <summary>Searches documents by free-text query and optional type/status filters, returning a ranked page.</summary>
internal sealed class SearchDocumentsHandler(IDocumentRepository repository)
    : RequestHandlerBase<SearchDocumentsRequest, SearchDocumentsResult>
{
    private const int MaxPageSize = 100;

    /// <inheritdoc />
    protected override IEnumerable<Error> ValidateRequest(SearchDocumentsRequest request)
    {
        if (request.Page < 1)
        {
            yield return Error.Validation("Page.Invalid", "Page must be 1 or greater.");
        }

        if (request.PageSize is < 1 or > MaxPageSize)
        {
            yield return Error.Validation("PageSize.Invalid", $"PageSize must be between 1 and {MaxPageSize}.");
        }
    }

    /// <inheritdoc />
    protected override async Task<ErrorOr<SearchDocumentsResult>> ExecuteAsync(
        SearchDocumentsRequest request,
        CancellationToken ct)
    {
        string? query = string.IsNullOrWhiteSpace(request.Query) ? null : request.Query.Trim();

        ErrorOr<(IReadOnlyList<DocumentListItem> Items, int TotalCount)> result =
            await repository.SearchAsync(1, query, request.Type, request.Status, request.Page, request.PageSize, ct);

        if (result.IsError)
        {
            return result.Errors;
        }

        return new SearchDocumentsResult(
            result.Value.Items,
            result.Value.TotalCount,
            request.Page,
            request.PageSize);
    }
}
