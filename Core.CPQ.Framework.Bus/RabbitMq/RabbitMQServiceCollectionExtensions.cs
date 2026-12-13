using Core.CPQ.Framework.Bus.RabbitMq.Config;
using Core.CPQ.Framework.Bus.RabbitMq.Consumers;
using Core.CPQ.Framework.Bus.RabbitMq.Services;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace Core.CPQ.Framework.Bus.RabbitMq;

public static class RabbitMqServiceCollectionExtensions
{
    public static IServiceCollection AddCoreRabbitMqModule(
        this IServiceCollection services,
        Action<RabbitMQConfig>? configure = null)
    {
        var rabbitMqConfig = new RabbitMQConfig();

        configure?.Invoke(rabbitMqConfig);

        ValidateRabbitMqConfig(rabbitMqConfig);

        services.AddSingleton<IConnection>(_ =>
        {
            var factory = new ConnectionFactory
            {
                HostName = rabbitMqConfig.HostName,
                Port = rabbitMqConfig.Port,
                UserName = rabbitMqConfig.UserName,
                Password = rabbitMqConfig.Password,
                VirtualHost = rabbitMqConfig.VirtualHost,
                RequestedHeartbeat = rabbitMqConfig.RequestedHeartbeat,
                NetworkRecoveryInterval = rabbitMqConfig.NetworkRecoveryInterval,
                AutomaticRecoveryEnabled = true,
                TopologyRecoveryEnabled = rabbitMqConfig.TopologyRecovery,
            };

            return factory.CreateConnectionAsync().GetAwaiter().GetResult();
        });

        services.AddSingleton<IRabbitMQService, RabbitMQService>();
        services.AddSingleton<IRabbitPublisher, RabbitPublisher>();
        services.AddSingleton<IRabbitExceptionClassifier, DefaultRabbitExceptionClassifier>();

        return services;
    }

    public static IServiceCollection AddRabbitMqConsumer<TMessage, TConsumer>(
        this IServiceCollection services,
        Action<RabbitConsumerOptions> configure)
        where TConsumer : class, IRabbitMessageConsumer<TMessage>
    {
        ArgumentNullException.ThrowIfNull(configure);

        var options = new RabbitConsumerOptions();
        configure(options);

        services.AddScoped<TConsumer>();
        services.AddSingleton(new RabbitConsumerRegistration<TMessage, TConsumer>(options));
        services.AddHostedService<RabbitMessageConsumerHostedService<TMessage, TConsumer>>();

        return services;
    }

    private static void ValidateRabbitMqConfig(RabbitMQConfig rabbitMqConfig)
    {
        if (rabbitMqConfig == null)
            throw new ArgumentNullException(nameof(rabbitMqConfig), "RabbitMQ configuration cannot be null");

        if (string.IsNullOrEmpty(rabbitMqConfig.HostName))
            throw new ArgumentException("HostName is required", nameof(rabbitMqConfig.HostName));

        if (string.IsNullOrEmpty(rabbitMqConfig.UserName))
            throw new ArgumentException("UserName is required", nameof(rabbitMqConfig.UserName));

        if (string.IsNullOrEmpty(rabbitMqConfig.Password))
            throw new ArgumentException("Password is required", nameof(rabbitMqConfig.Password));
    }
}
