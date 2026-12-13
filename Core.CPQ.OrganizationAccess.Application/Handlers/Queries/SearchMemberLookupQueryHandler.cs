using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Core.CPQ.OrganizationAccess.Contract.Services;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Queries;

internal sealed class SearchMemberLookupQueryHandler(IMemberLookupService memberLookupService)
    : IQueryHandler<SearchMemberLookupQuery, SearchMemberLookupResult>
{
    public async Task<SearchMemberLookupResult> Handle(
        SearchMemberLookupQuery query,
        CancellationToken ct = default)
    {
        try
        {
            var response = await memberLookupService.SearchAsync(
                query.Context,
                query.Search,
                query.LastFio,
                query.LastMembershipId,
                query.Limit,
                ct);

            return response;
        }
        catch (Exception exception) when (exception is NotFoundException or ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "member_lookup.search_failed");
        }
    }
}
