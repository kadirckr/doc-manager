using Docs.Domain.Enums;

namespace Docs.Application.UseCases.SearchDocuments;

/// <summary>
/// Request for searching/listing documents. All parameters are optional; when
/// <see cref="Query"/> is empty this behaves as a plain (filtered) listing.
/// </summary>
/// <param name="Query">Free-text search term (matched via full-text search on the file name).</param>
/// <param name="Type">Optional document type filter.</param>
/// <param name="Status">Optional document status filter.</param>
/// <param name="Page">1-based page number.</param>
/// <param name="PageSize">Number of items per page.</param>
public sealed record SearchDocumentsRequest(
    string? Query = null,
    DocumentType? Type = null,
    DocumentStatus? Status = null,
    int Page = 1,
    int PageSize = 10);
