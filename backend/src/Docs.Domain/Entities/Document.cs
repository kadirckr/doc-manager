namespace Docs.Domain.Entities;

/// <summary>Document record stored in the database. File content is not persisted.</summary>
public sealed class Document
{
    /// <summary>Unique identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Original file name — shown to the user and used for full-text search.</summary>
    public required string FileName { get; init; }

    /// <summary>Actual file name on disk (GUID + extension). Prevents path traversal and name collisions.</summary>
    public required string StorageKey { get; init; }

    /// <summary>Identifier of the user who uploaded the document.</summary>
    public required int UserId { get; init; }

    /// <summary>Upload timestamp (UTC).</summary>
    public required DateTime UploadedAt { get; init; }
}
