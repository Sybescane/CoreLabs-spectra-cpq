namespace Core.CPQ.Framework.Auth.Abstractions;

/// <summary>
/// Информация о «текущем» пользователе/тенанте.  
/// Все свойства могут быть null – это значит, что контекст не установлен
/// (например, запрос анонимный или worker без задаваемого tenant).  
/// </summary>
public interface ICurrentUserAccessor
{
    Guid? AccountId       { get; }
    Guid? MembershipId    { get; }
    string? Email           { get; }
    string? Fio             { get; }
    Guid? CompanyId       { get; }
    string? Role            { get; }
    bool    IsAuthenticated { get; }
    IReadOnlyCollection<string> Permissions { get; }
}
