using System.Text.Json;
using Core.CPQ.Documents.Domain.Documents;
using Core.CPQ.Documents.Infrastructure.Persistence.Entities;

namespace Core.CPQ.Documents.Infrastructure.Mappers;

internal static class DocumentTemplatePersistenceMapper
{
    public static IReadOnlyCollection<string> DeserializeReferencedVariables(string? referencedVariablesJson)
    {
        if (string.IsNullOrWhiteSpace(referencedVariablesJson))
            return [];

        return JsonSerializer.Deserialize<List<string>>(referencedVariablesJson, JsonSerializerOptions.Default) ?? [];
    }

    public static DocumentTemplate ToModel(this DocumentTemplateEntity entity)
    {
        return DocumentTemplate.Restore(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.PublishedVersionId,
            entity.DraftVersionId,
            entity.IsArchived,
            entity.AuditInfo);
    }

    public static DocumentTemplateEntity ToEntity(this DocumentTemplate model)
    {
        return new DocumentTemplateEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            Name = model.Name,
            Description = model.Description,
            PublishedVersionId = model.PublishedVersionId,
            DraftVersionId = model.DraftVersionId,
            IsArchived = model.IsArchived,
            AuditInfo = model.AuditInfo
        };
    }

    public static DocumentTemplateVersion ToModel(this DocumentTemplateVersionEntity entity)
    {
        return DocumentTemplateVersion.Restore(
            entity.Id,
            entity.DocumentTemplateId,
            entity.Number,
            entity.Status,
            entity.HtmlContent,
            DeserializeReferencedVariables(entity.ReferencedVariablesJson),
            entity.CreatedAt,
            entity.CreatedBy,
            entity.PublishedAt,
            entity.PublishedBy,
            entity.ConcurrencyToken);
    }

    public static DocumentTemplateVersionEntity ToEntity(this DocumentTemplateVersion model)
    {
        return new DocumentTemplateVersionEntity
        {
            Id = model.Id,
            DocumentTemplateId = model.DocumentTemplateId,
            Number = model.Number,
            Status = model.Status,
            HtmlContent = model.HtmlContent,
            ReferencedVariablesJson = JsonSerializer.Serialize(model.ReferencedVariables, JsonSerializerOptions.Default),
            CreatedAt = model.CreatedAt,
            CreatedBy = model.CreatedBy,
            PublishedAt = model.PublishedAt,
            PublishedBy = model.PublishedBy,
            ConcurrencyToken = model.ConcurrencyToken
        };
    }
}
