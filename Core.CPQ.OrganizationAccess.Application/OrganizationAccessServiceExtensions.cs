using System.Runtime.CompilerServices;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Application.Handlers.Commands;
using Core.CPQ.OrganizationAccess.Application.Handlers.Queries;
using Core.CPQ.OrganizationAccess.Application.Initializers;
using Core.CPQ.OrganizationAccess.Application.Services;
using Core.CPQ.OrganizationAccess.Application.Services.Memberships;
using Core.CPQ.OrganizationAccess.Application.Services.Roles;
using Core.CPQ.OrganizationAccess.Contract.Commands;
using Core.CPQ.OrganizationAccess.Contract.Config;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Dto.Profile;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.Extensions.DependencyInjection;

[assembly: InternalsVisibleTo("Core.CPQ.Tests")]
namespace Core.CPQ.OrganizationAccess.Application;

public static class OrganizationAccessServiceExtensions
{
    public static IServiceCollection AddOrganizationAccessService(this IServiceCollection services, AdminMembershipConfig adminMembershipConfig)
    {
        services.AddSingleton(adminMembershipConfig);
        services.AddScoped<MemberDtoAssembler>();
        services.AddScoped<IMembershipManagementService, MembershipManagementService>();
        services.AddScoped<IMembershipDirectoryService, MembershipDirectoryService>();
        services.AddScoped<MemberLookupService>();
        services.AddScoped<IMemberLookupService>(sp => sp.GetRequiredService<MemberLookupService>());
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<IAdminMembershipBootstrapService, AdminMembershipBootstrapService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IOrgStructService, OrgStructService>();
        services.AddScoped<AdminMembershipInitializer>();

        services.AddQueryHandler<GetMembersQuery, GetMembersResult, GetMembersQueryHandler>();
        services.AddQueryHandler<GetMemberQuery, GetMemberResult, GetMemberQueryHandler>();
        services.AddQueryHandler<GetMembersByDepartmentQuery, GetMembersByDepartmentResult, GetMembersByDepartmentQueryHandler>();
        services.AddQueryHandler<GetMembersByRoleQuery, GetMembersByRoleResult, GetMembersByRoleQueryHandler>();
        services.AddCommandHandler<UpdateMemberCommand, UpdateMemberResult, UpdateMemberCommandHandler>();
        services.AddQueryHandler<SearchMemberLookupQuery, SearchMemberLookupResult, SearchMemberLookupQueryHandler>();
        services.AddQueryHandler<GetMemberLookupQuery, GetMemberLookupResult, GetMemberLookupQueryHandler>();
        services.AddQueryHandler<GetCurrentUserInfoQuery, GetCurrentUserInfoResult, GetCurrentUserInfoQueryHandler>();

        return services;
    }

    public static async ValueTask UseOrganizationAccessService(this IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var adminInitializer = scope.ServiceProvider.GetRequiredService<AdminMembershipInitializer>();
        await adminInitializer.Initialize();
    }
}
