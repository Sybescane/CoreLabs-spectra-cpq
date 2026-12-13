using Core.CPQ.Documents.Application.Mappers;
using Core.CPQ.Documents.Application.Persistence.Repositories;
using Core.CPQ.Documents.Contract.Queries;
using Core.CPQ.Documents.Contract.Responses;
using Core.CPQ.Documents.Domain.Documents;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;

namespace Core.CPQ.Documents.Application.Handlers;

internal sealed class GetDocumentTemplateQueryHandler(
    IDocumentTemplateRepository documentTemplateRepository)
    : IQueryHandler<GetDocumentTemplateQuery, DocumentTemplateResponse>
{
    public async Task<DocumentTemplateResponse> Handle(
        GetDocumentTemplateQuery query,
        CancellationToken ct = default)
    {
        var template = await documentTemplateRepository.GetByIdAsync(
                           query.Company.CompanyId,
                           query.TemplateId,
                           ct)
                       ?? throw new NotFoundException<DocumentTemplate>(query.TemplateId);

        var draftVersion = template.DraftVersionId is null
            ? null
            : await documentTemplateRepository.GetDraftVersionAsync(template.Id, ct);

        return DocumentTemplateMapper.ToResponse(template, draftVersion);
    }
}
