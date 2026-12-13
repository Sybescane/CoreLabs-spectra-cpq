using Core.CPQ.Documents.Application.Persistence.Repositories;
using Core.CPQ.Documents.Contract.Queries;
using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;

namespace Core.CPQ.Documents.Application.Handlers;

internal sealed class GetDocumentTemplatesQueryHandler(
    IDocumentTemplateRepository documentTemplateRepository)
    : IQueryHandler<GetDocumentTemplatesQuery, List<DocumentTemplateListItemResponse>>
{
    public Task<List<DocumentTemplateListItemResponse>> Handle(
        GetDocumentTemplatesQuery query,
        CancellationToken ct = default)
    {
        return documentTemplateRepository.GetListAsync(
            query.Company.CompanyId,
            query.IncludeArchived,
            ct);
    }
}
