using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Core.CPQ.OrganizationAccess.Contract.Services;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Queries;

internal sealed class GetMemberLookupQueryHandler(IMemberLookupService memberLookupService)
    : IQueryHandler<GetMemberLookupQuery, GetMemberLookupResult>
{
    public async Task<GetMemberLookupResult> Handle(GetMemberLookupQuery query, CancellationToken ct = default)
    {
        try
        {
            var response = await memberLookupService.GetByIdAsync(
                query.Company,
                query.MembershipId,
                ct);

            return response;
        }
        catch (Exception exception) when (exception is NotFoundException or ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "member_lookup.not_found");
        }
    }
}
