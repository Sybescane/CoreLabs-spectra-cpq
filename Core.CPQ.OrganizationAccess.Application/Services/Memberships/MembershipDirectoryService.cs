using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.OrganizationAccess.Domain.Enums;

namespace Core.CPQ.OrganizationAccess.Application.Services.Memberships;

internal sealed class MembershipDirectoryService(
    IMembershipRepository membershipRepository,
    MemberDtoAssembler memberDtoAssembler)
    : IMembershipDirectoryService
{
    public async Task<MemberDto?> GetByIdAsync(Guid membershipId, CancellationToken ct = default)
    {
        var membership = await membershipRepository.GetByIdAsync(membershipId, ct);
        return membership is null ? null : await memberDtoAssembler.ToDtoAsync(membership, ct);
    }

    public async Task<MemberDto?> GetByIdAsync(
        CompanyContext company,
        Guid membershipId,
        CancellationToken ct = default)
    {
        var membership = await membershipRepository.GetByIdAndCompanyAsync(membershipId, company.CompanyId, ct);
        return membership is null ? null : await memberDtoAssembler.ToDtoAsync(membership, ct);
    }

    public async Task<bool> CanAssignAsync(RequestContext context, Guid membershipId, CancellationToken ct = default)
    {
        var currentMembership = context.Actor.MembershipId.HasValue
            ? await membershipRepository.GetByIdAndCompanyAsync(
                context.Actor.MembershipId.Value,
                context.CompanyId,
                ct)
            : null;

        if (currentMembership is null)
            throw new NotFoundException("Current user membership not found");

        var targetMembership = await membershipRepository.GetByIdAndCompanyAsync(membershipId, context.CompanyId, ct);
        if (targetMembership is null || targetMembership.Status != MembershipStatus.Active)
            return false;

        return targetMembership.DepartmentId == currentMembership.DepartmentId;
    }

    public async Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        CompanyContext company,
        IReadOnlyCollection<Guid> membershipIds,
        CancellationToken ct = default)
    {
        if (membershipIds.Count == 0)
            return [];

        var uniqueMembershipIds = membershipIds
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();

        if (uniqueMembershipIds.Length == 0)
            return [];

        var memberships = await membershipRepository.GetActiveByCompanyAndIdsAsync(
            company.CompanyId,
            uniqueMembershipIds,
            ct);

        return await memberDtoAssembler.ToNameMapAsync(memberships, ct);
    }
}
