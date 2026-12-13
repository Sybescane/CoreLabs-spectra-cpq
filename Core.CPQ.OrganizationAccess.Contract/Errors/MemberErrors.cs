using Core.CPQ.Framework.Results;

namespace Core.CPQ.OrganizationAccess.Contract.Errors;

public sealed record MemberNotFoundError(Guid MemberId) : IErrorResult
{
    public string Code => "members.not_found";

    public string Message => $"Участник с ID '{MemberId}' не найден";

    public ErrorType Type => ErrorType.NotFound;
}
