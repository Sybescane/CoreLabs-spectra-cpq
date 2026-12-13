using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Support.Infrastructure.Entities;

internal class SupportRequestEntity : CompanyEntity
{
    public Guid Id { get; set; }

    public Guid MembershipId { get; set; }

    public string Comment { get; set; } = null!;

    public bool IsContactAllowed { get; set; }

    public string? PageUrl { get; set; }
    public string? PageName { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<SupportRequestAttachmentEntity> Attachments { get; set; } = [];
}