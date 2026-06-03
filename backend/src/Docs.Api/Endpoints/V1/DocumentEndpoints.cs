using Docs.Api.Common;
using Docs.Application.BuildingBlocks;
using Docs.Application.UseCases.CheckDocumentExists;
using Docs.Application.UseCases.SearchDocuments;
using Docs.Application.UseCases.UploadDocument;
using Docs.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Docs.Api.Endpoints.V1;

/// <summary>
/// Minimal API endpoints for documents. Mapped explicitly from Program.cs.
/// </summary>
public static class DocumentEndpoints
{
    public static IEndpointRouteBuilder MapDocumentEndpoints(this IEndpointRouteBuilder routes)
    {
        RouteGroupBuilder group = routes
            .MapGroup("/api/v1/documents")
            .WithTags("Documents");

        group.MapGet("/exists", async (
                string fileName,
                IDispatcher dispatcher,
                CancellationToken ct) =>
            {
                ErrorOr.ErrorOr<CheckDocumentExistsResult> result =
                    await dispatcher.DispatchAsync<CheckDocumentExistsRequest, CheckDocumentExistsResult>(
                        new CheckDocumentExistsRequest(fileName), ct);

                return result.ToApiResult();
            })
            .WithName("CheckDocumentExists")
            .WithSummary("Returns whether a document with the given file name already exists.");

        group.MapGet("/", async (
                string? q,
                DocumentType? type,
                DocumentStatus? status,
                int? page,
                int? pageSize,
                IDispatcher dispatcher,
                CancellationToken ct) =>
            {
                SearchDocumentsRequest request = new(
                    Query: q,
                    Type: type,
                    Status: status,
                    Page: page ?? 1,
                    PageSize: pageSize ?? 10);

                ErrorOr.ErrorOr<SearchDocumentsResult> result =
                    await dispatcher.DispatchAsync<SearchDocumentsRequest, SearchDocumentsResult>(request, ct);

                return result.ToApiResult();
            })
            .WithName("SearchDocuments")
            .WithSummary("Searches and lists documents with an optional full-text query and type/status filters.");

        group.MapPost("/", async (
                IFormFile file,
                [FromForm] DocumentType type,
                [FromForm] DocumentStatus status,
                IDispatcher dispatcher,
                CancellationToken ct) =>
            {
                UploadDocumentRequest request = new(file.FileName, type, status);

                ErrorOr.ErrorOr<UploadDocumentResult> result =
                    await dispatcher.DispatchAsync<UploadDocumentRequest, UploadDocumentResult>(request, ct);

                return result.ToApiResult();
            })
            .WithName("UploadDocument")
            .DisableAntiforgery()
            .WithSummary("Registers a document record with a type and status. On a name collision the record is auto-versioned, not blocked.");

        return routes;
    }
}
