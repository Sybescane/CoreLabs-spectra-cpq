using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;

namespace Core.CPQ.OrganizationAccess.Contract.Queries;

public sealed record GetMemberLookupQuery(
    CompanyContext Company,
    Guid MembershipId) : IQuery<GetMemberLookupResult>;

public union GetMemberLookupResult(MemberLookupDto, Error);
