using Core.CPQ.Documents.Application.Handlers;
using Core.CPQ.Documents.Contract.Commands;
using Core.CPQ.Documents.Contract.Queries;
using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Documents.Application;

public static class DocumentsServiceCollectionExtensions
{
    public static IServiceCollection AddDocumentsModule(this IServiceCollection services)
    {
        services.AddCommandHandler<CreateDocumentTemplateCommand, DocumentTemplateResponse, CreateDocumentTemplateCommandHandler>();
        services.AddCommandHandler<UpdateDocumentTemplateDraftCommand, DocumentTemplateVersionResponse, UpdateDocumentTemplateDraftCommandHandler>();
        services.AddCommandHandler<ValidateDocumentTemplateHtmlCommand, DocumentTemplateHtmlValidationResponse, ValidateDocumentTemplateHtmlCommandHandler>();
        services.AddQueryHandler<GetDocumentTemplatesQuery, List<DocumentTemplateListItemResponse>, GetDocumentTemplatesQueryHandler>();
        services.AddQueryHandler<GetDocumentTemplateQuery, DocumentTemplateResponse, GetDocumentTemplateQueryHandler>();

        return services;
    }
}
