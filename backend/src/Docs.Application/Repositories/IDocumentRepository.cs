using Docs.Application.Documents;
using Docs.Domain.Entities;
using Docs.Domain.Enums;
using ErrorOr;

namespace Docs.Application.Repositories;

/// <summary>
/// Persistence operations for documents. Implemented in the Infrastructure layer.
/// </summary>
public interface IDocumentRepository
{
    /// <summary>Returns true if a document with the exact display name already exists for the given user.</summary>
    Task<ErrorOr<bool>> ExistsByFileNameAsync(int userId, string fileName, CancellationToken ct = default);

    /// <summary>Inserts a document and its metadata together (single transaction).</summary>
    Task<ErrorOr<Success>> AddAsync(Document document, DocumentMeta meta, CancellationToken ct = default);

    /// <summary>Full-text searches documents belonging to the given user with optional filters; documents without meta are included with null type/status.</summary>
    Task<ErrorOr<(IReadOnlyList<DocumentListItem> Items, int TotalCount)>> SearchAsync(
        int userId,
        string? query,
        DocumentType? type,
        DocumentStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default);
}
