using Docs.Application.Documents;

namespace Docs.Application.UseCases.SearchDocuments;

/// <summary>
/// Result of a document search: a single page of items plus the total match count
/// (used for the "N documents found" feedback) and the paging echo.
/// </summary>
/// <param name="Items">The documents on the current page.</param>
/// <param name="TotalCount">Total number of documents matching the query/filters.</param>
/// <param name="Page">The page that was returned.</param>
/// <param name="PageSize">The page size that was applied.</param>
public sealed record SearchDocumentsResult(
    IReadOnlyList<DocumentListItem> Items,
    int TotalCount,
    int Page,
    int PageSize);
