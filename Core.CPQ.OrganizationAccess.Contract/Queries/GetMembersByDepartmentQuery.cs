using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;

namespace Core.CPQ.OrganizationAccess.Contract.Queries;

public sealed record GetMembersByDepartmentQuery(
    CompanyContext Company,
    Guid DepartmentId) : IQuery<GetMembersByDepartmentResult>;

public union GetMembersByDepartmentResult(List<MemberDto>, Error);
