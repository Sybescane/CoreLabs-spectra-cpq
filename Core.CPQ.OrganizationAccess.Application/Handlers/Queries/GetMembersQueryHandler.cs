using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Application.Services.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Queries;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Queries;

internal sealed class GetMembersQueryHandler(
    IMembershipRepository membershipRepository,
    MemberDtoAssembler memberDtoAssembler)
    : IQueryHandler<GetMembersQuery, GetMembersResult>
{
    public async Task<GetMembersResult> Handle(GetMembersQuery query, CancellationToken ct = default)
    {
        try
        {
            var memberships = await membershipRepository.GetActiveByCompanyAsync(query.Company.CompanyId, ct);
            var projections = await memberDtoAssembler.ToLookupProjectionsAsync(memberships, ct);
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                var matchingIds = projections
                    .Where(x => Contains(x.DisplayName, term)
                                || Contains(x.Email, term)
                                || Contains(x.Position, term))
                    .Select(x => x.MembershipId)
                    .ToHashSet();

                memberships = memberships
                    .Where(x => matchingIds.Contains(x.Id))
                    .ToList();
            }

            var members = await memberDtoAssembler.ToDtosAsync(memberships, ct);

            return members;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "members.query_failed");
        }
    }

    private static bool Contains(string? source, string term)
    {
        return source?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
    }
}
