using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Errors;

namespace Core.CPQ.OrganizationAccess.Contract.Queries;

public sealed record GetMemberQuery(
    CompanyContext Company,
    Guid MemberId) : IQuery<GetMemberResult>;

public union GetMemberResult(MemberDto, MemberNotFoundError, Error);
