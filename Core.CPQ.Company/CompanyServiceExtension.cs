using Core.CPQ.Company.Config;
using Core.CPQ.Company.Contract;
using Core.CPQ.Company.Contract.Dto;
using Core.CPQ.Company.Contract.Interfaces;
using Core.CPQ.Company.Contract.Queries;
using Core.CPQ.Company.Handlers;
using Core.CPQ.Company.Services;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Features;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Company;

public static class CompanyServiceExtension
{
    public static IServiceCollection AddCompanyService(this IServiceCollection services, AdminCompanyConfig adminCompanyConfig)
    {
        services.AddSystemFeatures();
        services.AddMemoryCache();
        services.AddScoped<ICompanyServices, CompanyServices>();
        services.AddScoped<IFeatureChecker, FeatureChecker>();
        services.AddSingleton<IFeatureStateCache, InMemoryFeatureStateCache>();
        services.AddScoped<ISystemFeatureService, SystemFeatureService>();
        services.AddScoped<IAdminCompanyInitializer, AdminCompanyInitializer>();
        services.AddQueryHandler<GetCompanyByIdQuery, CompanyResponse, GetCompanyByIdHandler>();
        services.AddSingleton(adminCompanyConfig);

        return services;
    }

    public static async ValueTask UseCompanyService(this IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var adminInitializer = scope.ServiceProvider.GetRequiredService<IAdminCompanyInitializer>();
        await adminInitializer.Initialize();
    }
}
