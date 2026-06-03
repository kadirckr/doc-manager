using Docs.Application.BuildingBlocks;
using Docs.Application.Repositories;
using ErrorOr;

namespace Docs.Application.UseCases.CheckDocumentExists;

/// <summary>
/// Use case: checks whether a document with the given file name already exists.
/// Used by the frontend before uploading to warn the user about potential versioning.
/// </summary>
internal sealed class CheckDocumentExistsHandler(IDocumentRepository repository)
    : RequestHandlerBase<CheckDocumentExistsRequest, CheckDocumentExistsResult>
{
    /// <inheritdoc />
    protected override async Task<ErrorOr<CheckDocumentExistsResult>> ExecuteAsync(
        CheckDocumentExistsRequest request,
        CancellationToken ct)
    {
        ErrorOr<bool> result = await repository.ExistsByFileNameAsync(1, request.FileName, ct);

        if (result.IsError)
            return result.Errors;

        return new CheckDocumentExistsResult(result.Value);
    }
}
