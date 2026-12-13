using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Mail.Config;
using Core.CPQ.Framework.Mail.Contracts;
using Core.CPQ.Framework.Mail.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.Framework.Mail;

public static class MailServiceCollectionExtensions
{
    public static IServiceCollection AddCoreMailModule(this IServiceCollection services, Action<MailConfig> configure)
    {
        var mailConfig = new MailConfig();
        if(mailConfig == null)
        {
            throw new Exception("MailSettings is required configuration section");
        }
        configure?.Invoke(mailConfig);
        
        services.AddSingleton(mailConfig);

        services.Configure<MailConfig>(options =>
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

        services.AddSingleton<ISmtpClientFactory, SmtpClientFactory>();
        services.AddScoped<MailService>();
        services.AddScoped<IMailService>(provider =>
        {
            var innerService = provider.GetRequiredService<MailService>();
            var currentUserAccessor = provider.GetRequiredService<ICurrentUserAccessor>();
            var logger = provider.GetRequiredService<ILogger<DevelopmentMailServiceDecorator>>();
            var hostEnvironment = provider.GetRequiredService<IHostEnvironment>();

            return new DevelopmentMailServiceDecorator(
                innerService,
                currentUserAccessor,
                logger,
                hostEnvironment);
        });
        
        return services;
    }
}