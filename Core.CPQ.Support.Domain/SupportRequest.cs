using Core.CPQ.Framework.Common.Exceptions;

namespace Core.CPQ.Support.Domain;

public class SupportRequest
{
    public Guid Id { get; private set; }
    public Guid MembershipId { get; private set; }
    public Guid CompanyId { get; private set; }
    public string Comment { get; private set; } = null!;
    public bool IsContactAllowed { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<SupportRequestAttachment> _attachments = [];
    public IReadOnlyCollection<SupportRequestAttachment> Attachments => _attachments;

    private SupportRequest() {}

    public static SupportRequest Create(
        Guid companyId,
        Guid membershipId,
        string comment,
        bool isContactAllowed)
    {
        if (string.IsNullOrWhiteSpace(comment))
            throw new DomainException("Comment is required");

        if (!isContactAllowed)
            throw new DomainException("User must accept contact consent");

        return new SupportRequest
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            MembershipId = membershipId,
            Comment = comment,
            IsContactAllowed = isContactAllowed,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddAttachment(string fileName, string objectName)
    {
        _attachments.Add(new SupportRequestAttachment(fileName, objectName, SupportStorageBuckets.SupportRequest));
    }

    public void AddAttachment(SupportRequestAttachment attachment)
    {
        _attachments.Add(attachment);
    }

    public static SupportRequest Restore(
        Guid id,
        Guid companyId,
        Guid membershipId,
        string comment,
        bool isContactAllowed,
        DateTime createdAt,
        IEnumerable<SupportRequestAttachment> attachments)
    {
        var request = new SupportRequest
        {
            Id = id,
            CompanyId = companyId,
            MembershipId = membershipId,
            Comment = comment,
            IsContactAllowed = isContactAllowed,
            CreatedAt = createdAt
        };

        foreach (var a in attachments)
            request.AddAttachment(a);

        return request;
    }
}
