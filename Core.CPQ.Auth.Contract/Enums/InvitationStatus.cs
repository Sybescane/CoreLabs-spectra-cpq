namespace Core.CPQ.Auth.Contract.Enums;
public enum InvitationStatus
{
    Pending = 0,      // Ожидает использования
    Accepted = 1,     // Приглашение принято
    Expired = 2,      // Истекло по времени
    Revoked = 3,      // Отозвано администратором
    Failed = 4        // Ошибка при принятии
}