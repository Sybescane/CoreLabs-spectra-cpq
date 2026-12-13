using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Application.Services.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Queries;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Queries;

internal sealed class GetMembersByDepartmentQueryHandler(
    IMembershipRepository membershipRepository,
    MemberDtoAssembler memberDtoAssembler)
    : IQueryHandler<GetMembersByDepartmentQuery, GetMembersByDepartmentResult>
{
    public async Task<GetMembersByDepartmentResult> Handle(GetMembersByDepartmentQuery query, CancellationToken ct = default)
    {
        try
        {
            var memberships = await membershipRepository.GetActiveByCompanyAndDepartmentAsync(
                query.Company.CompanyId,
                query.DepartmentId,
                ct);
            var members = await memberDtoAssembler.ToDtosAsync(memberships, ct);

            return members;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "members.department_query_failed");
        }
    }
}
