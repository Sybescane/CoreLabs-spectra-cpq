using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;

namespace Core.CPQ.OrganizationAccess.Contract.Queries;

public sealed record GetMembersByRoleQuery(
    CompanyContext Company,
    Guid RoleId) : IQuery<GetMembersByRoleResult>;

public union GetMembersByRoleResult(List<MemberDto>, Error);
