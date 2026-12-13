using System.Text.RegularExpressions;

namespace Core.CPQ.OrganizationAccess.Application.Services.Memberships;

internal static class MemberValidator
{
    internal static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email не может быть пустым");
        }

        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        if (!emailRegex.IsMatch(email))
        {
            throw new ArgumentException("Некорректный формат email");
        }

        if (email.Length > 254)
        {
            throw new ArgumentException("Email слишком длинный (максимум 254 символа)");
        }
    }

    internal static void ValidateMemberInfo(string fio, string? position)
    {
        if (string.IsNullOrWhiteSpace(fio))
        {
            throw new ArgumentException("ФИО не может быть пустым");
        }

        if (fio.Trim().Length < 2)
        {
            throw new ArgumentException("ФИО должно содержать минимум 2 символа");
        }

        if (fio.Length > 200)
        {
            throw new ArgumentException("ФИО слишком длинное (максимум 200 символов)");
        }

        if (!string.IsNullOrWhiteSpace(position) && position.Length > 100)
        {
            throw new ArgumentException("Должность слишком длинная (максимум 100 символов)");
        }
    }
}
