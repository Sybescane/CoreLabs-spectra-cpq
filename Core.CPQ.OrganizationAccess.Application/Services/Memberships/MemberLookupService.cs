using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.OrganizationAccess.Domain.Entities;

namespace Core.CPQ.OrganizationAccess.Application.Services.Memberships;

internal class MemberLookupService(
    IMembershipRepository membershipRepository,
    MemberDtoAssembler memberDtoAssembler)
    : IMemberLookupService
{
    public async Task<MemberSearchCursorResponse> SearchAsync(
        RequestContext context,
        string? search,
        string? lastFio,
        Guid? lastMembershipId,
        int limit,
        CancellationToken ct)
    {
        var currentMembership = await ResolveCurrentMembershipAsync(context, ct)
                                ?? throw new NotFoundException("Current user membership not found");

        var memberships = await membershipRepository.GetActiveByCompanyAndDepartmentAsync(
            context.CompanyId,
            currentMembership.DepartmentId,
            ct);

        var projections = await memberDtoAssembler.ToLookupProjectionsAsync(memberships, ct);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            projections = projections
                .Where(x => Contains(x.DisplayName, term) || Contains(x.Email, term))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(lastFio) && lastMembershipId.HasValue)
        {
            var cursorFio = lastFio;
            var cursorId = lastMembershipId.Value;
            projections = projections
                .Where(x => string.Compare(x.DisplayName, cursorFio, StringComparison.Ordinal) > 0
                            || (x.DisplayName == cursorFio && x.MembershipId.CompareTo(cursorId) > 0))
                .ToList();
        }

        var ordered = projections
            .OrderBy(x => x.DisplayName)
            .ThenBy(x => x.MembershipId)
            .Take(limit + 1)
            .ToList();

        var slice = ordered.Take(limit).ToList();
        var last = slice.LastOrDefault();

        return new MemberSearchCursorResponse
        {
            Items = slice.Select(u => new MemberLookupDto(u.MembershipId, u.DisplayName)).ToList(),
            HasMore = ordered.Count > limit,
            NextLastFio = last?.DisplayName,
            NextLastMembershipId = last?.MembershipId
        };
    }

    public async Task<MemberLookupDto> GetByIdAsync(CompanyContext company, Guid membershipId, CancellationToken ct)
    {
        var membership = await membershipRepository.GetByIdAndCompanyAsync(membershipId, company.CompanyId, ct);
        if (membership is null || membership.CompanyId != company.CompanyId)
            throw new NotFoundException("Member not found");

        var projection = (await memberDtoAssembler.ToLookupProjectionsAsync([membership], ct)).Single();
        return new MemberLookupDto(projection.MembershipId, projection.DisplayName);
    }

    private async Task<Membership?> ResolveCurrentMembershipAsync(RequestContext context, CancellationToken ct)
    {
        return context.Actor.MembershipId.HasValue
            ? await membershipRepository.GetByIdAndCompanyAsync(
                context.Actor.MembershipId.Value,
                context.CompanyId,
                ct)
            : null;
    }

    private static bool Contains(string? source, string term)
    {
        return source?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
    }
}
