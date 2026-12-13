using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;

namespace Core.CPQ.Documents.Domain.Documents;

public sealed class DocumentTemplate : DomainEntity
{
    private DocumentTemplate()
    {
    }

    public Guid CompanyId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid? PublishedVersionId { get; private set; }

    public Guid? DraftVersionId { get; private set; }

    public bool IsArchived { get; private set; }

    public AuditInfo AuditInfo { get; private set; } = null!;

    public static DocumentTemplate Create(
        Guid companyId,
        string name,
        string? description,
        Guid createdBy,
        Guid? id = null)
    {
        if (companyId == Guid.Empty)
            throw new DomainException("CompanyId is required.");

        if (createdBy == Guid.Empty)
            throw new DomainException("CreatedBy is required.");

        var template = new DocumentTemplate
        {
            Id = id ?? Guid.NewGuid(),
            CompanyId = companyId,
            AuditInfo = AuditInfo.Create(createdBy)
        };

        template.UpdateInfo(name, description, createdBy);

        return template;
    }

    public static DocumentTemplate Restore(
        Guid id,
        Guid companyId,
        string name,
        string? description,
        Guid? publishedVersionId,
        Guid? draftVersionId,
        bool isArchived,
        AuditInfo auditInfo)
    {
        return new DocumentTemplate
        {
            Id = id,
            CompanyId = companyId,
            Name = name,
            Description = description,
            PublishedVersionId = publishedVersionId,
            DraftVersionId = draftVersionId,
            IsArchived = isArchived,
            AuditInfo = auditInfo
        };
    }

    public void UpdateInfo(string name, string? description, Guid updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Document template name is required.");

        if (updatedBy == Guid.Empty)
            throw new DomainException("UpdatedBy is required.");

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        AuditInfo.Touch(updatedBy);
    }

    public void SetDraftVersion(Guid versionId, Guid updatedBy)
    {
        if (versionId == Guid.Empty)
            throw new DomainException("Draft version id is required.");

        DraftVersionId = versionId;
        AuditInfo.Touch(updatedBy);
    }

    public void PublishVersion(Guid versionId, Guid updatedBy)
    {
        if (versionId == Guid.Empty)
            throw new DomainException("Published version id is required.");

        PublishedVersionId = versionId;
        DraftVersionId = null;
        AuditInfo.Touch(updatedBy);
    }

    public void Archive(Guid updatedBy)
    {
        if (updatedBy == Guid.Empty)
            throw new DomainException("UpdatedBy is required.");

        IsArchived = true;
        AuditInfo.Touch(updatedBy);
    }
}
