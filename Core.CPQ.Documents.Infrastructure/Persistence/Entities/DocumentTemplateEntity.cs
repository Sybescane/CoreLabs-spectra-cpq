using Core.CPQ.Framework.Persistence;
using Core.CPQ.Framework.Common;

namespace Core.CPQ.Documents.Infrastructure.Persistence.Entities;

public sealed class DocumentTemplateEntity : CompanyEntity
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public Guid? PublishedVersionId { get; set; }

    public Guid? DraftVersionId { get; set; }

    public bool IsArchived { get; set; }

    public required AuditInfo AuditInfo { get; set; }

    public List<DocumentTemplateVersionEntity> Versions { get; set; } = [];
}
