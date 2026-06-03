namespace Docs.Application.UseCases.UploadDocument;

/// <summary>
/// Result of an upload.
/// </summary>
/// <param name="Id">The new document's identifier.</param>
/// <param name="FileName">The stored display name (may differ from the original if it was auto-versioned).</param>
/// <param name="WasRenamed">
/// True when a document with the same name already existed and this upload was saved under a
/// versioned name (e.g. "report_v2.pdf") instead of being blocked.
/// </param>
public sealed record UploadDocumentResult(
    Guid Id,
    string FileName,
    bool WasRenamed);
