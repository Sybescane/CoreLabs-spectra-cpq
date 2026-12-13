namespace Core.CPQ.Framework.Common;

public class AuditInfo
{
    public DateTime CreatedAt { get; private set; }

    public Guid CreatedBy { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public Guid UpdatedBy { get; private set; }

    private AuditInfo()
    {
    }

    public static AuditInfo Create(Guid subjectId)
    {
        return Create(subjectId, DateTime.UtcNow);
    }

    public static AuditInfo Create(Guid subjectId, DateTime now)
    {
        return new AuditInfo
        {
            CreatedAt = now,
            CreatedBy = subjectId,
            UpdatedAt = now,
            UpdatedBy = subjectId
        };
    }

    public static AuditInfo Restore(
        DateTime createdAt,
        Guid createdBy,
        DateTime updatedAt,
        Guid updatedBy)
    {
        return new AuditInfo
        {
            CreatedAt = createdAt,
            CreatedBy = createdBy,
            UpdatedAt = updatedAt,
            UpdatedBy = updatedBy
        };
    }

    public void Touch(Guid subjectId)
    {
        Touch(subjectId, DateTime.UtcNow);
    }

    public void Touch(Guid subjectId, DateTime now)
    {
        UpdatedAt = now;
        UpdatedBy = subjectId;
    }
}
