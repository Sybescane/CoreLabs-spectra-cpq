using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Auth.Contract.Services;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Features;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Contract.Dto.Profile;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Queries;

internal class GetCurrentUserInfoQueryHandler(
    IMembershipRepository membershipRepository,
    IRoleRepository roleRepository,
    ICompanyRepository companyRepository,
    ISystemFeatureCatalog featureCatalog,
    IOrgUnitRepository orgStructRepository,
    IAccountService accountService)
    : IQueryHandler<GetCurrentUserInfoQuery, GetCurrentUserInfoResult>
{
    public async Task<GetCurrentUserInfoResult> Handle(GetCurrentUserInfoQuery query, CancellationToken ct)
    {
        try
        {
            var context = query.Context;
            var membershipId = context.Actor.MembershipId
                               ?? throw new InvalidOperationException("Membership context is required");

            var membership = await membershipRepository.GetByIdAsync(membershipId, ct)
                             ?? throw new InvalidOperationException("Membership not found");

            if (membership.CompanyId != context.CompanyId)
                throw new InvalidOperationException("Membership company does not match request company context");

            var role = await roleRepository.GetByIdAsync(membership.RoleId, ct);
            var department = await orgStructRepository.GetByIdAsync(membership.DepartmentId, ct);
            var company = await companyRepository.GetByIdAsync(membership.CompanyId, ct);
            var account = await accountService.GetByIdAsync(membership.AccountId, ct);

            if (role is null)
                throw new InvalidOperationException("Membership role not found");

            if (company is null)
                throw new InvalidOperationException("Membership company not found");

            var currentUser = new CurrentUserInfoResponse
            {
                MembershipId = membership.Id,
                AccountId = context.Actor.AccountId,
                Phone = account?.Phone,
                Email = account?.Email ?? context.Actor.Email ?? string.Empty,
                Fio = account?.Fio
                      ?? context.Actor.DisplayName
                      ?? context.Actor.Email
                      ?? string.Empty,
                Position = membership.Position,
                IsSuperAdmin = false,

                Role = new CurrentUserRoleInfo
                {
                    Id = role.Id,
                    Name = role.Name,
                    Permissions = PermissionList.GetAllPermissions()
                        .Where(x => role.Permissions.Contains(x.Id))
                        .Select(x => new CurrentUserRolePermission
                        {
                            Id = x.Id,
                            Name = x.Name
                        }).ToArray()
                },

                Department = new CurrentUserDepartmentInfo
                {
                    Id = department?.Id ?? membership.DepartmentId,
                    Name = department?.Name ?? "Неизвестный отдел"
                },

                Company = new CurrentUserCompanyInfo
                {
                    Id = company.Id,
                    Name = company.Name,
                    SystemFeatures = featureCatalog.GetAll()
                        .Where(x => company.SystemFeatures.Contains(x.Id))
                        .Select(x => new CurrentUserSystemFeature
                        {
                            Id = x.Id,
                            Name = x.Name
                        }).ToArray()
                }
            };

            return currentUser;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "current_profile.query_failed");
        }
    }
}
