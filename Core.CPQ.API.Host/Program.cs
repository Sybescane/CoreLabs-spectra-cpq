using System.Text;
using System.Text.Json.Serialization;
using Core.CPQ.API.Host.OpenApi;
using Core.CPQ.Auth;
using Core.CPQ.Auth.Api;
using Core.CPQ.Auth.Contract.Config;
using Core.CPQ.Auth.Infrastructure;
using Core.CPQ.Company;
using Core.CPQ.Company.Config;
using Core.CPQ.Company.Infrastructure;
using Core.CPQ.Documents.Api;
using Core.CPQ.Documents.Application;
using Core.CPQ.Documents.Infrastructure;
using Core.CPQ.Framework.Api;
using Core.CPQ.Framework.Api.Authorization;
using Core.CPQ.Framework.Api.Cors;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Auth;
using Core.CPQ.Framework.Bus.RabbitMq;
using Core.CPQ.Framework.Config;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.EfCore;
using Core.CPQ.Framework.FileStorage;
using Core.CPQ.Framework.Mail;
using Core.CPQ.Framework.Mail.Config;
using Core.CPQ.ProductConfigurator.Application;
using Core.CPQ.ProductConfigurator.Api;
using Core.CPQ.ProductConfigurator.Application.Configurator;
using Core.CPQ.ProductConfigurator.Application.Configurator.Converters;
using Core.CPQ.ProductConfigurator.Infrastructure;
using Core.CPQ.Support.Api;
using Core.CPQ.Support.Infrastructure.DI;
using Core.CPQ.OrganizationAccess.Application;
using Core.CPQ.OrganizationAccess.Api;
using Core.CPQ.OrganizationAccess.Contract.Config;
using Core.CPQ.OrganizationAccess.Infrastructure;
using Core.CPQ.WebPrices.Application;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Api;
using Core.CPQ.WebPrices.Infrastructure;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using Serilog;
using Serilog.Sinks.Elasticsearch;

namespace Core.CPQ.API.Host;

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
                IndexFormat = "cpq-logs-{0:yyyy.MM}",
                EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog
             })
             .CreateLogger();
        var builder = WebApplication.CreateBuilder(args);
        builder.Host.UseSerilog();

        builder.Services.AddHealthChecks();
        builder.Services.AddCoreErrorHandling();
        var controllers = builder.Services.AddControllers()
            .AddJsonOptions(opts =>
            {
                opts.JsonSerializerOptions.Converters.Add(new FieldConfigConverter());
                opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                opts.JsonSerializerOptions.AllowTrailingCommas = true;
                opts.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });

        controllers
            .AddAuthControllers()
            .AddOrganizationAccessControllers()
            .AddDocumentsControllers()
            .AddProductConfiguratorControllers()
            .AddSupportControllers()
            .AddFrameworkControllers();
        
        builder.Services.AddCoreCors(builder.Configuration);
        
        Log.Information("=== ДИАГНОСТИКА КОНФИГУРАЦИИ ===");
        Log.Information("Environment: {Environment}", builder.Environment.EnvironmentName);

        builder.Services
            .AddCurrentUserAccessor()
            .AddRequestContextFactory()
            .AddCqrs()
            .AddLoggingBehavior()
            .AddMetricsBehavior()
            .AddTracingBehavior();

        builder.Services
            .AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("core-cpq-api"))
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter(CqrsMetrics.MeterName)
                    .AddMeter(WebPricesMetrics.MeterName)
                    .AddPrometheusExporter();
            })
            .WithTracing(tracing => tracing.AddSource(CqrsDiagnostics.ActivitySourceName));
        
        var postgresConnectionString = builder.Configuration.GetConnectionString("Postgres");
        if (string.IsNullOrEmpty(postgresConnectionString))
        {
            throw new Exception("Postgres connection string is not configured properly.");
        }
        var productConfiguratorConnectionString =
            builder.Configuration.GetConnectionString("ProductConfiguratorPostgres");
        if (string.IsNullOrEmpty(productConfiguratorConnectionString))
        {
            throw new Exception("ProductConfiguratorPostgres connection string is not configured properly.");
        }
        
        var organizationAccessConnectionString = builder.Configuration.GetConnectionString("OrganizationAccessPostgres");
        if (string.IsNullOrEmpty(organizationAccessConnectionString))
        {
            throw new Exception("OrganizationAccessPostgres connection string is not configured properly.");
        }
        
        var authConnectionString = builder.Configuration.GetConnectionString("AuthPostgres");
        if (string.IsNullOrEmpty(authConnectionString))
        {
            throw new Exception("AuthPostgres connection string is not configured properly.");
        }

        var webPricesConnectionString = builder.Configuration.GetConnectionString("WebPricesPostgres");
        if (string.IsNullOrEmpty(webPricesConnectionString))
        {
            throw new Exception("WebPricesPostgres connection string is not configured properly.");
        }

        var documentsConnectionString = builder.Configuration.GetConnectionString("DocumentsPostgres");
        if (string.IsNullOrEmpty(documentsConnectionString))
        {
            throw new Exception("DocumentsPostgres connection string is not configured properly.");
        }

        var companyConnectionString = builder.Configuration.GetConnectionString("CompanyPostgres");
        if (string.IsNullOrEmpty(companyConnectionString))
        {
            throw new Exception("CompanyPostgres connection string is not configured properly.");
        }

        var supportConnectionString = builder.Configuration.GetConnectionString("SupportPostgres");
        if (string.IsNullOrEmpty(supportConnectionString))
        {
            throw new Exception("SupportPostgres connection string is not configured properly.");
        }
        
        var minioSettings = builder.Configuration.GetSection("Minio").Get<MinioStorageSettings>();
        if (minioSettings is null)
        {
            throw new Exception("Minio settings are not configured properly.");
        }
        
        builder.Services.AddCoreFileStorage(minioSettings);
        var mailConfig = builder.Configuration.GetSection("MailSettings").Get<MailConfig>();
        if (mailConfig is null)
        {
            throw new Exception("MailSettings configuration is not configured properly.");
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
        // Libs
        builder.Services.AddConfigurator();
        builder.Services.AddConfigOptions();
        
        // Modules
        builder.Services.AddCoreRabbitMqModule(cfg =>
        {
            builder.Configuration.GetSection("RabbitMq").Bind(cfg);
        });
        builder.Services.AddAuthService(builder.Configuration);
        builder.Services.AddAuthInfrastructure(authConnectionString);
        var adminCompanyConfig = builder.Configuration.GetSection("AdminCompany").Get<AdminCompanyConfig>();
        if (adminCompanyConfig == null)
        {
            throw new Exception("AdminCompany configuration is not configured properly.");
        }
        builder.Services.AddCompanyService(adminCompanyConfig)
            .AddCompanyInfrastructure(companyConnectionString, postgresConnectionString);
        var adminMembershipConfig = builder.Configuration.GetSection("AdminMembership").Get<AdminMembershipConfig>();
        if (adminMembershipConfig == null)
        {
            throw new Exception("AdminMembership configuration is not configured properly.");
        }

        builder.Services.AddOrganizationAccessService(adminMembershipConfig)
            .AddOrganizationAccessInfrastructure(organizationAccessConnectionString)
            .AddDocumentsModule()
            .AddDocumentsInfrastructure(documentsConnectionString)
            .AddProductConfiguratorService()
            .AddProductConfiguratorInfrastructure(productConfiguratorConnectionString)
            .AddWebPricesModule(
                options => builder.Configuration.GetSection("WebPrices").Bind(options),
                options => builder.Configuration.GetSection("WebPrices:Metrics").Bind(options),
                options => builder.Configuration.GetSection("WebPrices:SourcePriorities").Bind(options))
            .AddWebPricesInfrastructure(
                webPricesConnectionString,
                options => builder.Configuration.GetSection("YandexSearch").Bind(options))
            .AddSupportModule(supportConnectionString);
        
        RegisterAuthentification(builder.Services, builder.Configuration);
        builder.Services.AddCustomerAuthorizationHandlers();

        var app = builder.Build();

        app.Services.ValidateCqrsHandlers();

        app.UseCoreErrorHandling();

        // Init framework
        await app.Services.UseDbMigratorsAsync();
        await app.Services.InitBucketsAsync();
        app.UseOpenApi();
        
        // Init services
        await app.Services.UseCompanyInfrastructureAsync();
        await app.Services.UseCompanyService();
        await app.Services.UseOrganizationAccessService();
        await app.Services.UseAuthService();
        
        app.UseHttpsRedirection();
        app.UseCors(CoreCorsServiceCollectionExtensions.DefaultPolicyName);
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/health");
        app.MapPrometheusScrapingEndpoint("/metrics");
        app.MapControllers();
        app.MapWebPricesApi();

        await app.RunAsync();
    }
    
    private static void RegisterAuthentification(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfiguration>(configuration.GetSection("jwt"));

        var jwtConfig = configuration.GetSection("jwt").Get<JwtConfiguration>() ?? throw new Exception("Необходимо указать настройки jwt в конфигурации");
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
                ValidAudience = jwtConfig.GetCustomerAudience(),
                ValidateIssuer = true,
                ValidIssuer = jwtConfig.Issuer,
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                    return Task.CompletedTask;
                },
                OnChallenge = context =>
                {
                    Console.WriteLine($"Challenge: {context.Error} - {context.ErrorDescription}");
                    return Task.CompletedTask;
                }
            };
        })
        .AddJwtBearer(RefreshTokenScheme, options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
                ValidateLifetime = true,
                ValidateAudience = true,
                ValidAudience = jwtConfig.GetCustomerAudience(),
                ValidateIssuer = true,
                ValidIssuer = jwtConfig.Issuer,
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder(AccessTokenScheme)
                .RequireAuthenticatedUser()
                .AddRequirements(new CompanyAccessRequirement())
                .Build();

            options.AddPolicy("AccessTokenPolicy", policy =>
            {
                policy.AuthenticationSchemes.Add(AccessTokenScheme);
                policy.RequireAuthenticatedUser();
                policy.AddRequirements(new CompanyAccessRequirement());
            });

            options.AddPolicy("RefreshTokenPolicy", policy =>
            {
                policy.AuthenticationSchemes.Add(RefreshTokenScheme);
                policy.RequireAuthenticatedUser();
            });

        });

    }
}
