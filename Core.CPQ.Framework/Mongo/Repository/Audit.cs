using Core.CPQ.Framework.Auth.Abstractions;

namespace Core.CPQ.Framework.Mongo.Repository;
/// <summary>
/// Сущность, использующаяся для пользователя с ролью администратор для понимания, когда были внесены изменения в ту или иную запись
/// </summary>
public class Audit
{
    /// <summary>
    /// Кем создано ID
    /// </summary>
    public string? CreatorId{ get; set; }
    /// <summary>
    /// Имя создателя
    /// </summary>
    public string? CreatorName { get; set; }
    /// <summary>
    /// Кем обновлено ID 
    /// </summary>
    public string? UpdatedId { get; set; }
    /// <summary>
    /// Кем обновлено имя
    /// </summary>
    public string? UpdatedName { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }

    public Audit(ICurrentUserAccessor currentUserService)
    {
        var subjectId = ResolveAuditSubjectId(currentUserService);
        CreatorId = subjectId;
        CreatorName = currentUserService.Fio;
        UpdatedId = subjectId;
        UpdatedName = currentUserService.Fio;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string? ResolveAuditSubjectId(ICurrentUserAccessor currentUserService)
    {
        return (currentUserService.MembershipId
                ?? currentUserService.AccountId)?.ToString();
    }
}
