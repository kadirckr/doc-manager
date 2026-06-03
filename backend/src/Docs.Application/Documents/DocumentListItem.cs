using Docs.Domain.Enums;

namespace Docs.Application.Documents;

/// <summary>
/// Read model for a single document in a search/list result.
/// <see cref="Type"/> and <see cref="Status"/> are nullable because older documents
/// may not have an enrichment (Layer B) row yet.
/// </summary>
public sealed record DocumentListItem(
    Guid Id,
    string FileName,
    DateTime UploadedAt,
    DocumentType? Type,
    DocumentStatus? Status);
