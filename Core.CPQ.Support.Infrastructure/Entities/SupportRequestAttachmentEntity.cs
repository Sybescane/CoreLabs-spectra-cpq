namespace Core.CPQ.Support.Infrastructure.Entities;

internal class SupportRequestAttachmentEntity
{
    public Guid Id { get; set; }

    public Guid SupportRequestId { get; set; }

    public SupportRequestEntity SupportRequest { get; set; } = null!;

    public string FileName { get; set; } = null!;
    public string ObjectName { get; set; } = null!;
    public string BucketName { get; set; } = null!;
}