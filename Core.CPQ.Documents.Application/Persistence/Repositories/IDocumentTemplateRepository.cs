using Core.CPQ.Documents.Contract.Responses;
using Core.CPQ.Documents.Domain.Documents;

namespace Core.CPQ.Documents.Application.Persistence.Repositories;

public interface IDocumentTemplateRepository
{
    Task<List<DocumentTemplateListItemResponse>> GetListAsync(
        Guid companyId,
        bool includeArchived,
        CancellationToken ct = default);

    Task<DocumentTemplate?> GetByIdAsync(
        Guid companyId,
        Guid templateId,
        CancellationToken ct = default);

    Task<DocumentTemplateVersion?> GetDraftVersionAsync(
        Guid templateId,
        CancellationToken ct = default);

    void UpdateDraftVersion(DocumentTemplateVersion draftVersion);

    Task AddAsync(
        DocumentTemplate template,
        DocumentTemplateVersion draftVersion,
        CancellationToken ct = default);
}
