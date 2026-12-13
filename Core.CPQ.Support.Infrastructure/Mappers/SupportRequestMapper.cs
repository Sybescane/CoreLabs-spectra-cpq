using Core.CPQ.Support.Domain;
using Core.CPQ.Support.Infrastructure.Entities;

namespace Core.CPQ.Support.Infrastructure.Mappers;

internal static class SupportRequestMapper
{
    public static SupportRequestEntity ToEntity(SupportRequest domain)
    {
        return new SupportRequestEntity
        {
            Id = domain.Id,
            CompanyId = domain.CompanyId,
            MembershipId = domain.MembershipId,
            Comment = domain.Comment,
            IsContactAllowed = domain.IsContactAllowed,
            CreatedAt = domain.CreatedAt,
            Attachments = domain.Attachments
                .Select(ToEntity)
                .ToList()
        };
    }

    private static SupportRequestAttachmentEntity ToEntity(SupportRequestAttachment domain)
    {
        return new SupportRequestAttachmentEntity
        {
            Id = domain.Id,
            FileName = domain.FileName,
            ObjectName = domain.ObjectName,
            BucketName = domain.BucketName
        };
    }
    
    public static SupportRequest ToDomain(SupportRequestEntity entity)
    {
        var attachments = entity.Attachments
            .Select(ToDomain)
            .ToList();

        return SupportRequest.Restore(
            id: entity.Id,
            companyId: entity.CompanyId,
            membershipId: entity.MembershipId,
            comment: entity.Comment,
            isContactAllowed: entity.IsContactAllowed,
            createdAt: entity.CreatedAt,
            attachments: attachments
        );
    }

    private static SupportRequestAttachment ToDomain(SupportRequestAttachmentEntity entity)
    {
        return new SupportRequestAttachment(
            fileName: entity.FileName,
            objectName: entity.ObjectName,
            bucketName: entity.BucketName
        );
    }
    
    private static SupportRequestAttachmentEntity ToEntity(SupportRequestAttachment domain, Guid requestId)
    {
        return new SupportRequestAttachmentEntity
        {
            Id = domain.Id,
            SupportRequestId = requestId,
            FileName = domain.FileName,
            ObjectName = domain.ObjectName,
            BucketName = domain.BucketName
        };
    }
}
