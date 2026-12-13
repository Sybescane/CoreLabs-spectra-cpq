using Core.CPQ.Framework.Common.Exceptions;

namespace Core.CPQ.Documents.Domain.Documents;

public sealed class DocumentTemplateVersion
{
    private List<string> _referencedVariables = [];

    private DocumentTemplateVersion()
    {
    }

    public Guid Id { get; private set; }

    public Guid DocumentTemplateId { get; private set; }

    public int Number { get; private set; }

    public DocumentTemplateVersionStatus Status { get; private set; }

    public string HtmlContent { get; private set; } = string.Empty;

    public IReadOnlyCollection<string> ReferencedVariables => _referencedVariables;

    public DateTime CreatedAt { get; private set; }

    public Guid CreatedBy { get; private set; }

    public DateTime? PublishedAt { get; private set; }

    public Guid? PublishedBy { get; private set; }

    public Guid ConcurrencyToken { get; private set; }

    public static DocumentTemplateVersion CreateDraft(
        Guid documentTemplateId,
        string htmlContent,
        IEnumerable<string> referencedVariables,
        Guid createdBy,
        int number = 1,
        Guid? id = null)
    {
        if (documentTemplateId == Guid.Empty)
            throw new DomainException("DocumentTemplateId is required.");

        if (createdBy == Guid.Empty)
            throw new DomainException("CreatedBy is required.");

        if (number <= 0)
            throw new DomainException("Version number must be greater than zero.");

        var version = new DocumentTemplateVersion
        {
            Id = id ?? Guid.NewGuid(),
            DocumentTemplateId = documentTemplateId,
            Number = number,
            Status = DocumentTemplateVersionStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy,
            ConcurrencyToken = Guid.NewGuid()
        };

        version.UpdateDraft(htmlContent, referencedVariables, version.ConcurrencyToken);

        return version;
    }

    public static DocumentTemplateVersion Restore(
        Guid id,
        Guid documentTemplateId,
        int number,
        DocumentTemplateVersionStatus status,
        string htmlContent,
        IEnumerable<string> referencedVariables,
        DateTime createdAt,
        Guid createdBy,
        DateTime? publishedAt,
        Guid? publishedBy,
        Guid concurrencyToken)
    {
        return new DocumentTemplateVersion
        {
            Id = id,
            DocumentTemplateId = documentTemplateId,
            Number = number,
            Status = status,
            HtmlContent = htmlContent,
            _referencedVariables = referencedVariables.Distinct(StringComparer.Ordinal).OrderBy(x => x).ToList(),
            CreatedAt = createdAt,
            CreatedBy = createdBy,
            PublishedAt = publishedAt,
            PublishedBy = publishedBy,
            ConcurrencyToken = concurrencyToken
        };
    }

    public void UpdateDraft(
        string htmlContent,
        IEnumerable<string> referencedVariables,
        Guid expectedConcurrencyToken)
    {
        EnsureDraft();

        if (expectedConcurrencyToken != ConcurrencyToken)
            throw new DomainException("Document template draft has been changed by another request.");

        if (string.IsNullOrWhiteSpace(htmlContent))
            throw new DomainException("Html content is required.");

        HtmlContent = htmlContent ?? throw new DomainException("Html content is required.");
        _referencedVariables.Clear();
        _referencedVariables.AddRange(referencedVariables.Distinct(StringComparer.Ordinal).OrderBy(x => x));
        ConcurrencyToken = Guid.NewGuid();
    }

    public void Publish(Guid publishedBy, DateTime publishedAt)
    {
        EnsureDraft();

        if (publishedBy == Guid.Empty)
            throw new DomainException("PublishedBy is required.");

        Status = DocumentTemplateVersionStatus.Published;
        PublishedAt = publishedAt;
        PublishedBy = publishedBy;
        ConcurrencyToken = Guid.NewGuid();
    }

    public void Supersede()
    {
        if (Status != DocumentTemplateVersionStatus.Published)
            throw new DomainException("Only published document template version can be superseded.");

        Status = DocumentTemplateVersionStatus.Superseded;
    }

    private void EnsureDraft()
    {
        if (Status != DocumentTemplateVersionStatus.Draft)
            throw new DomainException("Only draft document template version can be changed.");
    }
}
