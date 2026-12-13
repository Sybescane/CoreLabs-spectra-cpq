using Core.CPQ.Documents.Application.Mappers;
using Core.CPQ.Documents.Application.Persistence;
using Core.CPQ.Documents.Application.Persistence.Repositories;
using Core.CPQ.Documents.Application.Services;
using Core.CPQ.Documents.Contract.Commands;
using Core.CPQ.Documents.Contract.Responses;
using Core.CPQ.Documents.Domain.Documents;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.Documents.Application.Handlers;

internal sealed class UpdateDocumentTemplateDraftCommandHandler(
    IDocumentTemplateRepository documentTemplateRepository,
    IDocumentTemplateHtmlAnalyzer htmlAnalyzer,
    IDocumentsUnitOfWork unitOfWork,
    ILogger<UpdateDocumentTemplateDraftCommandHandler> logger)
    : ICommandHandler<UpdateDocumentTemplateDraftCommand, DocumentTemplateVersionResponse>
{
    public async Task<DocumentTemplateVersionResponse> Handle(
        UpdateDocumentTemplateDraftCommand command,
        CancellationToken ct = default)
    {
        var template = await documentTemplateRepository.GetByIdAsync(
                           command.Context.CompanyId,
                           command.TemplateId,
                           ct)
                       ?? throw new NotFoundException<DocumentTemplate>(command.TemplateId);

        if (template.DraftVersionId is null)
            throw new InvalidOperationException("У шаблона документа нет черновика.");

        var draftVersion = await documentTemplateRepository.GetDraftVersionAsync(template.Id, ct)
                           ?? throw new NotFoundException<DocumentTemplateVersion>(template.DraftVersionId);

        if (draftVersion.Id != template.DraftVersionId)
            throw new InvalidOperationException("Черновик шаблона документа поврежден.");

        if (command.Request.ConcurrencyToken == Guid.Empty)
            throw new ArgumentException("ConcurrencyToken is required.", nameof(command.Request.ConcurrencyToken));

        if (draftVersion.ConcurrencyToken != command.Request.ConcurrencyToken)
            throw new InvalidDataException("Черновик был изменен другим запросом. Обновите данные и повторите действие.");

        var htmlAnalysis = htmlAnalyzer.Analyze(command.Request.HtmlContent);

        draftVersion.UpdateDraft(
            command.Request.HtmlContent,
            htmlAnalysis.ReferencedVariables,
            command.Request.ConcurrencyToken);

        documentTemplateRepository.UpdateDraftVersion(draftVersion);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "UpdateDocumentTemplateDraft: draft {DraftVersionId} updated for template {TemplateId}",
            draftVersion.Id,
            template.Id);

        return DocumentTemplateMapper.ToVersionResponse(draftVersion);
    }
}
