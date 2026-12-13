using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Application.Services.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Errors;
using Core.CPQ.OrganizationAccess.Contract.Queries;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Queries;

internal sealed class GetMemberQueryHandler(
    IMembershipRepository membershipRepository,
    MemberDtoAssembler memberDtoAssembler)
    : IQueryHandler<GetMemberQuery, GetMemberResult>
{
    public async Task<GetMemberResult> Handle(GetMemberQuery query, CancellationToken ct = default)
    {
        try
        {
            var membership = await membershipRepository.GetByIdAndCompanyAsync(
                query.MemberId,
                query.Company.CompanyId,
                ct);

            if (membership is null)
                return new MemberNotFoundError(query.MemberId);

            return await memberDtoAssembler.ToDtoAsync(membership, ct);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "members.query_failed");
        }
    }
}
