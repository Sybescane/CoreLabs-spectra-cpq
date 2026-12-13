using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;

namespace Core.CPQ.OrganizationAccess.Contract.Queries;

public sealed record GetMembersQuery(
    CompanyContext Company,
    string? Search) : IQuery<GetMembersResult>;

public union GetMembersResult(List<MemberDto>, Error);
