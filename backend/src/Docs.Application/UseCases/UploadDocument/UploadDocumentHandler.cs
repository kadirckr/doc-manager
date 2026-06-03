using Docs.Application.BuildingBlocks;
using Docs.Application.Repositories;
using Docs.Domain.Entities;
using ErrorOr;

namespace Docs.Application.UseCases.UploadDocument;

/// <summary>Registers a document record. On name collision the record is auto-versioned (e.g. report_v2.pdf).</summary>
internal sealed class UploadDocumentHandler(IDocumentRepository repository)
    : RequestHandlerBase<UploadDocumentRequest, UploadDocumentResult>
{
    private const int DefaultUserId = 1; // no auth in the MVP

    /// <inheritdoc />
    protected override IEnumerable<Error> ValidateRequest(UploadDocumentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FileName))
            yield return Error.Validation("FileName.Empty", "File name is required.");

        if (!Enum.IsDefined(request.Type))
            yield return Error.Validation("Type.Invalid", "Document type is not valid.");

        if (!Enum.IsDefined(request.Status))
            yield return Error.Validation("Status.Invalid", "Document status is not valid.");
    }

    /// <inheritdoc />
    protected override async Task<ErrorOr<UploadDocumentResult>> ExecuteAsync(
        UploadDocumentRequest request,
        CancellationToken ct)
    {
        ErrorOr<(string FinalName, bool WasRenamed)> nameResult = await ResolveFileNameAsync(request.FileName, ct);
        if (nameResult.IsError)
            return nameResult.Errors;

        (string finalName, bool wasRenamed) = nameResult.Value;

        Document document = new()
        {
            Id = Guid.CreateVersion7(),
            FileName = finalName,
            StorageKey = string.Empty,
            UserId = DefaultUserId,
            UploadedAt = DateTime.UtcNow,
        };

        DocumentMeta meta = new()
        {
            DocumentId = document.Id,
            Type = request.Type,
            Status = request.Status,
        };

        ErrorOr<Success> addResult = await repository.AddAsync(document, meta, ct);
        if (addResult.IsError)
            return addResult.Errors;

        return new UploadDocumentResult(document.Id, finalName, wasRenamed);
    }

    /// <summary>
    /// Returns the original name if free, otherwise the first available "name_vN.ext".
    /// </summary>
    private async Task<ErrorOr<(string FinalName, bool WasRenamed)>> ResolveFileNameAsync(
        string fileName,
        CancellationToken ct)
    {
        ErrorOr<bool> exists = await repository.ExistsByFileNameAsync(DefaultUserId, fileName, ct);
        if (exists.IsError)
            return exists.Errors;

        if (!exists.Value)
            return (fileName, false);

        string baseName = Path.GetFileNameWithoutExtension(fileName);
        string extension = Path.GetExtension(fileName);

        for (int version = 2; ; version++)
        {
            string candidate = $"{baseName}_v{version}{extension}";

            ErrorOr<bool> candidateExists = await repository.ExistsByFileNameAsync(DefaultUserId, candidate, ct);
            if (candidateExists.IsError)
                return candidateExists.Errors;

            if (!candidateExists.Value)
                return (candidate, true);
        }
    }
}
