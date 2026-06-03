using Docs.Domain.Enums;

namespace Docs.Domain.Entities;

/// <summary>
/// Enrichment layer (Layer B). Stores type and status in a new "document_meta" table
/// without touching the existing "documents" table.
/// Older documents may not have a row here → they show as "Unspecified" in search/list (LEFT JOIN).
/// </summary>
public sealed class DocumentMeta
{
    /// <summary>Identifier of the related document (FK → Document.Id).</summary>
    public required Guid DocumentId { get; init; }

    /// <summary>Document type.</summary>
    public required DocumentType Type { get; init; }

    /// <summary>Document status.</summary>
    public required DocumentStatus Status { get; init; }
}
