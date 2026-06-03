using Docs.Application.BuildingBlocks;
using Docs.Application.UseCases.CheckDocumentExists;
using Docs.Application.UseCases.GetEnums;
using Docs.Application.UseCases.SearchDocuments;
using Docs.Application.UseCases.UploadDocument;
using Microsoft.Extensions.DependencyInjection;

namespace Docs.Application;

/// <summary>
/// DI registrations for the Application layer. The dispatcher and use-case handlers are wired here.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDispatcher, Dispatcher>();

        // Use-case handlers
        services.AddScoped<IRequestHandler<SearchDocumentsRequest, SearchDocumentsResult>, SearchDocumentsHandler>();
        services.AddScoped<IRequestHandler<UploadDocumentRequest, UploadDocumentResult>, UploadDocumentHandler>();
        services.AddScoped<IRequestHandler<GetEnumsRequest, GetEnumsResult>, GetEnumsHandler>();
        services.AddScoped<IRequestHandler<CheckDocumentExistsRequest, CheckDocumentExistsResult>, CheckDocumentExistsHandler>();

        return services;
    }
}
