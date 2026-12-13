using Core.CPQ.Documents.Domain.Documents;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Documents.Infrastructure.Persistence.Entities;

public sealed class DocumentTemplateVersionEntity : Entity
{
    public Guid DocumentTemplateId { get; set; }

    public DocumentTemplateEntity DocumentTemplate { get; set; } = null!;

    public int Number { get; set; }

    public DocumentTemplateVersionStatus Status { get; set; }

    public required string HtmlContent { get; set; }

    public required string ReferencedVariablesJson { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? PublishedAt { get; set; }

    public Guid? PublishedBy { get; set; }

    public Guid ConcurrencyToken { get; set; }
}
