using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;

namespace Core.CPQ.OrganizationAccess.Contract.Commands;

public sealed record UpdateMemberCommand(
    CompanyContext Company,
    Guid MemberId,
    UpdateMemberRequest Request) : ICommand<UpdateMemberResult>;

public union UpdateMemberResult(Success, Error);
