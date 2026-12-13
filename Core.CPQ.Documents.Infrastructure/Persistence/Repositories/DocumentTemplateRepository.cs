using Core.CPQ.Documents.Application.Persistence.Repositories;
using Core.CPQ.Documents.Contract.Responses;
using Core.CPQ.Documents.Contract.Responses.Enums;
using Core.CPQ.Documents.Domain.Documents;
using Core.CPQ.Documents.Infrastructure.Mappers;
using Core.CPQ.Documents.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Documents.Infrastructure.Persistence.Repositories;

internal sealed class DocumentTemplateRepository(DocumentsDbContext context) : IDocumentTemplateRepository
{
    public async Task<List<DocumentTemplateListItemResponse>> GetListAsync(
        Guid companyId,
        bool includeArchived,
        CancellationToken ct = default)
    {
        var rows = await context.DocumentTemplates
            .AsNoTracking()
            .Where(template =>
                template.CompanyId == companyId &&
                (includeArchived || !template.IsArchived))
            .GroupJoin(
                context.DocumentTemplateVersions.AsNoTracking(),
                template => template.DraftVersionId,
                draftVersion => draftVersion.Id,
                (template, draftVersions) => new { template, draftVersions })
            .SelectMany(
                x => x.draftVersions.DefaultIfEmpty(),
                (x, draftVersion) => new { x.template, draftVersion })
            .OrderByDescending(x => x.template.AuditInfo.UpdatedAt)
            .ThenBy(x => x.template.Name)
            .Select(x => new DocumentTemplateListItemProjection(
                x.template.Id,
                x.template.Name,
                x.template.Description,
                x.template.PublishedVersionId,
                x.template.DraftVersionId,
                x.template.IsArchived,
                x.template.AuditInfo.UpdatedAt,
                x.draftVersion == null ? null : x.draftVersion.Number,
                x.draftVersion == null
                    ? null
                    : DocumentTemplateVersionStatusDto.Draft,
                x.draftVersion == null ? null : x.draftVersion.CreatedAt,
                x.draftVersion == null ? null : x.draftVersion.ConcurrencyToken,
                x.draftVersion == null ? null : x.draftVersion.ReferencedVariablesJson))
            .ToListAsync(ct);

        return rows
            .Select(x => new DocumentTemplateListItemResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    PublishedVersionId = x.PublishedVersionId,
                    DraftVersionId = x.DraftVersionId,
                    IsArchived = x.IsArchived,
                    UpdatedAt = x.UpdatedAt,
                    DraftVersionNumber = x.DraftVersionNumber,
                    DraftVersionStatus = x.DraftVersionStatus,
                    DraftCreatedAt = x.DraftCreatedAt,
                    DraftConcurrencyToken = x.DraftConcurrencyToken,
                    ReferencedVariables = DocumentTemplatePersistenceMapper.DeserializeReferencedVariables(
                        x.ReferencedVariablesJson)
                })
            .ToList();
    }

    public async Task<DocumentTemplate?> GetByIdAsync(
        Guid companyId,
        Guid templateId,
        CancellationToken ct = default)
    {
        var entity = await context.DocumentTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(
                template => template.Id == templateId && template.CompanyId == companyId,
                ct);

        return entity?.ToModel();
    }

    public async Task<DocumentTemplateVersion?> GetDraftVersionAsync(
        Guid templateId,
        CancellationToken ct = default)
    {
        var entity = await context.DocumentTemplateVersions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                version => version.DocumentTemplateId == templateId &&
                           version.Status == DocumentTemplateVersionStatus.Draft,
                ct);

        return entity?.ToModel();
    }

    public void UpdateDraftVersion(DocumentTemplateVersion draftVersion)
    {
        context.DocumentTemplateVersions.Update(draftVersion.ToEntity());
    }

    public async Task AddAsync(
        DocumentTemplate template,
        DocumentTemplateVersion draftVersion,
        CancellationToken ct = default)
    {
        await context.DocumentTemplates.AddAsync(template.ToEntity(), ct);
        await context.DocumentTemplateVersions.AddAsync(draftVersion.ToEntity(), ct);
    }

    private sealed record DocumentTemplateListItemProjection(
        Guid Id,
        string Name,
        string? Description,
        Guid? PublishedVersionId,
        Guid? DraftVersionId,
        bool IsArchived,
        DateTime UpdatedAt,
        int? DraftVersionNumber,
        DocumentTemplateVersionStatusDto? DraftVersionStatus,
        DateTime? DraftCreatedAt,
        Guid? DraftConcurrencyToken,
        string? ReferencedVariablesJson);
}
