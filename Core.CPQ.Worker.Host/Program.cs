using Core.CPQ.Auth;
using Core.CPQ.Auth.Infrastructure;
using Core.CPQ.Company;
using Core.CPQ.Company.Config;
using Core.CPQ.Company.Infrastructure;
using Core.CPQ.Framework.Auth;
using Core.CPQ.Framework.Bus.RabbitMq;
using Core.CPQ.Framework.Config;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.FileStorage;
using Core.CPQ.Framework.Mail;
using Core.CPQ.Framework.Mail.Config;
using Core.CPQ.Framework.Mongo;
using Core.CPQ.ProductConfigurator.Application;
using Core.CPQ.ProductConfigurator;
using Core.CPQ.ProductConfigurator.Application.Configurator;
using Core.CPQ.ProductConfigurator.Infrastructure;
using Core.CPQ.Support.Infrastructure.DI;
using Core.CPQ.OrganizationAccess;
using Core.CPQ.OrganizationAccess.Application;
using Core.CPQ.OrganizationAccess.Contract.Config;
using Core.CPQ.OrganizationAccess.Infrastructure;
using Core.CPQ.WebPrices.Application;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Infrastructure;
using Core.CPQ.WebPrices.Infrastructure.Search;
using Core.CPQ.WebPrices.Worker;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

namespace Core.CPQ.Worker.Host;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var aspNetCoreEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")) &&
            !string.IsNullOrWhiteSpace(aspNetCoreEnvironment))
        {
            Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", aspNetCoreEnvironment);
        }

        var host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureServices((context, services) =>
            {
                services.AddCurrentUserAccessor();
                
                services.AddConfigurator();
                services.AddConfigOptions();

                services
                    .AddCqrs()
                    .AddLoggingBehavior()
                    .AddMetricsBehavior()
                    .AddTracingBehavior();
                services
                    .AddOpenTelemetry()
                    .ConfigureResource(resource => resource.AddService("core-cpq-worker"))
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
                
                var minioSettings = context.Configuration.GetSection("Minio").Get<MinioStorageSettings>();
                if (minioSettings is null)
                {
                    throw new Exception("Minio settings are not configured properly.");
                }
                services.AddCoreFileStorage(minioSettings);     
                
                var mailConfig = context.Configuration.GetSection("MailSettings").Get<MailConfig>();
                if (mailConfig is null)
                {
                    throw new Exception("MailSettings configuration is not configured properly.");
                }
                services.AddCoreMailModule(options =>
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
                
                services.AddConfigurator();
                services.AddAuthService(context.Configuration);
                var authConnectionString = context.Configuration.GetConnectionString("AuthPostgres");
                if (string.IsNullOrEmpty(authConnectionString))
                {
                    throw new Exception("AuthPostgres connection string is not configured properly.");
                }
                services.AddAuthInfrastructure(authConnectionString);
                
                var adminCompanyConfig = context.Configuration.GetSection("AdminCompany").Get<AdminCompanyConfig>();
                if (adminCompanyConfig == null)
                {
                    throw new Exception("AdminCompany configuration is not configured properly.");
                }
                var companyConnectionString = context.Configuration.GetConnectionString("CompanyPostgres");
                if (string.IsNullOrEmpty(companyConnectionString))
                {
                    throw new Exception("CompanyPostgres connection string is not configured properly.");
                }
                services.AddCompanyService(adminCompanyConfig)
                    .AddCompanyInfrastructure(companyConnectionString);
                
                var adminMembershipConfig = context.Configuration.GetSection("AdminMembership").Get<AdminMembershipConfig>();
                if (adminMembershipConfig == null)
                {
                    throw new Exception("AdminMembership configuration is not configured properly.");
                }
                services.AddOrganizationAccessService(adminMembershipConfig);
                var organizationAccessConnectionString = context.Configuration.GetConnectionString("OrganizationAccessPostgres");
                if (string.IsNullOrEmpty(organizationAccessConnectionString))
                {
                    throw new Exception("OrganizationAccessPostgres connection string is not configured properly.");
                }
                services.AddOrganizationAccessInfrastructure(organizationAccessConnectionString);
                
                services.AddProductConfiguratorService();
                var productConfiguratorConnectionString =
                    context.Configuration.GetConnectionString("ProductConfiguratorPostgres");
                if (string.IsNullOrEmpty(productConfiguratorConnectionString))
                {
                    throw new Exception("ProductConfiguratorPostgres connection string is not configured properly.");
                }
                services.AddProductConfiguratorInfrastructure(productConfiguratorConnectionString);

                var supportConnectionString = context.Configuration.GetConnectionString("SupportPostgres");
                if (string.IsNullOrEmpty(supportConnectionString))
                {
                    throw new Exception("SupportPostgres connection string is not configured properly.");
                }
                services.AddSupportModule(supportConnectionString);

                var webPricesConnectionString = context.Configuration.GetConnectionString("WebPricesPostgres");
                if (string.IsNullOrEmpty(webPricesConnectionString))
                {
                    throw new Exception("WebPricesPostgres connection string is not configured properly.");
                }

                var yandexSearchConfig = context.Configuration.GetSection("YandexSearch").Get<YandexSearchOptions>();
                services
                    .AddWebPricesModule(
                        options => context.Configuration.GetSection("WebPrices").Bind(options),
                        options => context.Configuration.GetSection("WebPrices:Metrics").Bind(options),
                        options => context.Configuration.GetSection("WebPrices:SourcePriorities").Bind(options))
                    .AddWebPricesInfrastructure(
                        webPricesConnectionString,
                        options => context.Configuration.GetSection("YandexSearch").Bind(options))
                    .AddWebPricesWorkers(context.Configuration);
                
                services.AddCoreRabbitMqModule(cfg =>
                {
                    context.Configuration.GetSection("RabbitMq").Bind(cfg);
                });
            })
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseUrls(
                    Environment.GetEnvironmentVariable("WORKER_METRICS_URL")
                    ?? "http://0.0.0.0:8081");
                webBuilder.Configure(app =>
                {
                    app.UseRouting();
                    app.UseEndpoints(endpoints =>
                    {
                        endpoints.MapGet("/health", () => Results.Ok());
                        endpoints.MapPrometheusScrapingEndpoint("/metrics");
                    });
                });
            })
            .Build();

        host.Services.ValidateCqrsHandlers();

        await host.RunAsync();
    }
}
