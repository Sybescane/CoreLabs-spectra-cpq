using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Application.Services.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Core.CPQ.OrganizationAccess.Contract.Services;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Queries;

internal sealed class GetMembersByRoleQueryHandler(
    IMembershipRepository membershipRepository,
    MemberDtoAssembler memberDtoAssembler,
    IRoleService roleService)
    : IQueryHandler<GetMembersByRoleQuery, GetMembersByRoleResult>
{
    public async Task<GetMembersByRoleResult> Handle(GetMembersByRoleQuery query, CancellationToken ct = default)
    {
        try
        {
            var role = await roleService.GetRoleByIdAsync(query.Company, query.RoleId);
            if (role is null)
                throw new InvalidOperationException("Роль не найдена");

            var memberships = await membershipRepository.GetActiveByCompanyAndRoleAsync(
                query.Company.CompanyId,
                query.RoleId,
                ct);
            var members = await memberDtoAssembler.ToDtosAsync(memberships, ct);

            return members;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "members.role_query_failed");
        }
    }
}
