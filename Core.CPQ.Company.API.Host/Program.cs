using System.Text;
using System.Text.Json.Serialization;
using Core.CPQ.Company.API.Host.Authorization;
using Core.CPQ.Company.API.Host.Context;
using Core.CPQ.Company.API.Host.Endpoints;
using Core.CPQ.Company.API.Host.OpenApi;
using Core.CPQ.Auth;
using Core.CPQ.Auth.Contract.Config;
using Core.CPQ.Auth.Infrastructure;
using Core.CPQ.Company.Config;
using Core.CPQ.Company.Infrastructure;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Api.Cors;
using Core.CPQ.Framework.Auth;
using Core.CPQ.Framework.Config;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.EfCore;
using Core.CPQ.Framework.Features;
using Core.CPQ.Framework.Mail;
using Core.CPQ.Framework.Mail.Config;
using Core.CPQ.OrganizationAccess.Application;
using Core.CPQ.OrganizationAccess.Contract.Config;
using Core.CPQ.OrganizationAccess.Infrastructure;
using Core.CPQ.WebPrices.Contract;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using Serilog;
using Serilog.Sinks.Elasticsearch;

namespace Core.CPQ.Company.API.Host;

[UsedImplicitly]
public class Program
{
    private const string AccessTokenScheme = "AccessToken";
    private const string RefreshTokenScheme = "RefreshToken";

    public static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri("http://elasticsearch:9200"))
            {
                AutoRegisterTemplate = true,
                IndexFormat = "cpq-company-api-logs-{0:yyyy.MM}",
                EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog
            })
            .CreateLogger();

        var builder = WebApplication.CreateBuilder(args);
        builder.Host.UseSerilog();

        builder.Services.AddHealthChecks();
        builder.Services.AddCoreErrorHandling();

        builder.Services.ConfigureHttpJsonOptions(opts =>
        {
            opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            opts.SerializerOptions.AllowTrailingCommas = true;
            opts.SerializerOptions.PropertyNameCaseInsensitive = true;
        });

        builder.Services.AddCoreCors(builder.Configuration);

        builder.Services
            .AddCurrentUserAccessor()
            .AddPlatformAdminContext()
            .AddCqrs()
            .AddLoggingBehavior()
            .AddMetricsBehavior()
            .AddTracingBehavior();

        builder.Services
            .AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("core-cpq-company-api"))
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter(CqrsMetrics.MeterName)
                    .AddPrometheusExporter();
            })
            .WithTracing(tracing => tracing.AddSource(CqrsDiagnostics.ActivitySourceName));

        var postgresConnectionString = GetRequiredConnectionString(builder.Configuration, "Postgres");
        var companyConnectionString = GetRequiredConnectionString(builder.Configuration, "CompanyPostgres");
        var organizationAccessConnectionString = GetRequiredConnectionString(builder.Configuration, "OrganizationAccessPostgres");
        var authConnectionString = GetRequiredConnectionString(builder.Configuration, "AuthPostgres");

        var mailConfig = builder.Configuration.GetSection("MailSettings").Get<MailConfig>();
        if (mailConfig is null)
        {
            throw new InvalidOperationException("MailSettings configuration is not configured properly.");
        }

        builder.Services.AddCoreMailModule(options =>
        {
            options.Host = mailConfig.Host;
            options.Port = mailConfig.Port;
            options.UserName = mailConfig.UserName;
            options.Password = mailConfig.Password;
            options.From = mailConfig.From;
            options.DisplayName = mailConfig.DisplayName;
            options.UseSsl = mailConfig.UseSsl;
            options.MaxConnectionPoolSize = mailConfig.MaxConnectionPoolSize;
        });

        builder.Services.AddCoreOpenApi();
        builder.Services.AddConfigOptions();

        builder.Services.AddAuthService(builder.Configuration);
        builder.Services.AddAuthInfrastructure(authConnectionString);

        var adminCompanyConfig = builder.Configuration.GetSection("AdminCompany").Get<AdminCompanyConfig>();
        if (adminCompanyConfig is null)
        {
            throw new InvalidOperationException("AdminCompany configuration is not configured properly.");
        }

        builder.Services
            .AddCompanyService(adminCompanyConfig)
            .AddCompanyInfrastructure(companyConnectionString, postgresConnectionString);

        var adminMembershipConfig = builder.Configuration.GetSection("AdminMembership").Get<AdminMembershipConfig>();
        if (adminMembershipConfig is null)
        {
            throw new InvalidOperationException("AdminMembership configuration is not configured properly.");
        }

        builder.Services
            .AddOrganizationAccessService(adminMembershipConfig)
            .AddOrganizationAccessInfrastructure(organizationAccessConnectionString);
        builder.Services.AddSystemFeatureProvider<WebPricesFeatureProvider>();

        RegisterAuthentification(builder.Services, builder.Configuration);

        var app = builder.Build();

        app.Services.ValidateCqrsHandlers();

        app.UseCoreErrorHandling();

        await app.Services.UseDbMigratorsAsync();
        await app.Services.UseCompanyInfrastructureAsync();
        await app.Services.UseCompanyService();
        await app.Services.UseOrganizationAccessService();
        await app.Services.UseAuthService();

        app.UseOpenApi();
        app.UseHttpsRedirection();
        app.UseCors(CoreCorsServiceCollectionExtensions.DefaultPolicyName);
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/health");
        app.MapPrometheusScrapingEndpoint("/metrics");
        app.MapCompanyApiEndpoints();

        await app.RunAsync();
    }

    private static string GetRequiredConnectionString(IConfiguration configuration, string name)
    {
        return configuration.GetConnectionString(name)
               ?? throw new InvalidOperationException($"{name} connection string is not configured properly.");
    }

    private static void RegisterAuthentification(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfiguration>(configuration.GetSection("jwt"));

        var jwtConfig = configuration.GetSection("jwt").Get<JwtConfiguration>()
                        ?? throw new InvalidOperationException("Необходимо указать настройки jwt в конфигурации");
        var jwtKeyBytes = Encoding.ASCII.GetBytes(jwtConfig.Key);

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = AccessTokenScheme;
                options.DefaultChallengeScheme = AccessTokenScheme;
                options.DefaultForbidScheme = AccessTokenScheme;
            })
            .AddJwtBearer(AccessTokenScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
                    ValidateLifetime = true,
                    ValidateAudience = true,
                    ValidAudience = jwtConfig.GetAdminAudience(),
                    ValidateIssuer = true,
                    ValidIssuer = jwtConfig.Issuer,
                    ClockSkew = TimeSpan.Zero
                };
            })
            .AddJwtBearer(RefreshTokenScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
                    ValidateLifetime = true,
                    ValidateAudience = true,
                    ValidAudience = jwtConfig.GetAdminAudience(),
                    ValidateIssuer = true,
                    ValidIssuer = jwtConfig.Issuer,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder(AccessTokenScheme)
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy("AccessTokenPolicy", policy =>
            {
                policy.AuthenticationSchemes.Add(AccessTokenScheme);
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy("RefreshTokenPolicy", policy =>
            {
                policy.AuthenticationSchemes.Add(RefreshTokenScheme);
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(CpqAuthorizationPolicies.PlatformAdmin, policy =>
            {
                policy.AuthenticationSchemes.Add(AccessTokenScheme);
                policy.RequireAuthenticatedUser();
                policy.AddRequirements(new PlatformAdminRequirement());
            });
        });
    }
}
