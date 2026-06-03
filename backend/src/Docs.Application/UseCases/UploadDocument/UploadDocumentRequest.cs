using Docs.Domain.Enums;

namespace Docs.Application.UseCases.UploadDocument;

/// <summary>
/// Request to upload a document. The type and status are chosen by the user at upload time.
/// File content is accepted by the endpoint but not persisted.
/// </summary>
/// <param name="FileName">The original file name (used for display and search).</param>
/// <param name="Type">The selected document type.</param>
/// <param name="Status">The selected document status.</param>
public sealed record UploadDocumentRequest(
    string FileName,
    DocumentType Type,
    DocumentStatus Status);
