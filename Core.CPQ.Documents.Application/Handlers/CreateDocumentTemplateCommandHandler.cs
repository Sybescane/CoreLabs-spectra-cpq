using System.Threading;
using System.Threading.Tasks;
using Core.CPQ.Documents.Application.Mappers;
using Core.CPQ.Documents.Application.Persistence;
using Core.CPQ.Documents.Application.Persistence.Repositories;
using Core.CPQ.Documents.Application.Services;
using Core.CPQ.Documents.Contract.Commands;
using Core.CPQ.Documents.Contract.Responses;
using Core.CPQ.Documents.Domain.Documents;
using CoreLabs.Cqrs;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.Documents.Application.Handlers;

internal sealed class CreateDocumentTemplateCommandHandler(
    IDocumentTemplateRepository documentTemplateRepository,
    IDocumentTemplateHtmlAnalyzer htmlAnalyzer,
    IDocumentsUnitOfWork unitOfWork,
    ILogger<CreateDocumentTemplateCommandHandler> logger)
    : ICommandHandler<CreateDocumentTemplateCommand, DocumentTemplateResponse>
{
    public async Task<DocumentTemplateResponse> Handle(
        CreateDocumentTemplateCommand command,
        CancellationToken ct = default)
    {
        var context = command.Context;
        var request = command.Request;

        logger.LogInformation(
            "CreateDocumentTemplate: company={CompanyId}",
            context.CompanyId);

        var htmlAnalysis = htmlAnalyzer.Analyze(request.HtmlContent);

        var template = DocumentTemplate.Create(
            context.CompanyId,
            request.Name,
            request.Description,
            context.MembershipId);

        var draftVersion = DocumentTemplateVersion.CreateDraft(
            template.Id,
            request.HtmlContent,
            htmlAnalysis.ReferencedVariables,
            context.MembershipId);

        template.SetDraftVersion(draftVersion.Id, context.MembershipId);

        await documentTemplateRepository.AddAsync(template, draftVersion, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "CreateDocumentTemplate: template {TemplateId} created with draft {DraftVersionId}",
            template.Id,
            draftVersion.Id);

        return DocumentTemplateMapper.ToResponse(template, draftVersion);
    }
}
