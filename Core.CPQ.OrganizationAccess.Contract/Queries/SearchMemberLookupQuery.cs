using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;

namespace Core.CPQ.OrganizationAccess.Contract.Queries;

public sealed record SearchMemberLookupQuery(
    RequestContext Context,
    string? Search,
    string? LastFio,
    Guid? LastMembershipId,
    int Limit) : IQuery<SearchMemberLookupResult>;

public union SearchMemberLookupResult(MemberSearchCursorResponse, Error);
