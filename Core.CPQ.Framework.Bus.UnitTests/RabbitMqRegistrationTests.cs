using Core.CPQ.Framework.Bus.RabbitMq;
using Core.CPQ.Framework.Bus.RabbitMq.Consumers;
using Core.CPQ.Framework.Bus.RabbitMq.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.CPQ.Framework.Bus.UnitTests;

public sealed class RabbitMqRegistrationTests
{
    [Fact]
    public void AddRabbitMqConsumer_RegistersConsumerAsScoped()
    {
        var services = new ServiceCollection();

        services.AddRabbitMqConsumer<TestMessage, TestConsumer>(options =>
        {
            options.QueueName = "test.queue";
        });

        var descriptor = Assert.Single(services, x => x.ServiceType == typeof(TestConsumer));
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }

    [Fact]
    public void AddRabbitMqConsumer_RegistersConsumerRegistrationWithConfiguredOptions()
    {
        var services = new ServiceCollection();

        services.AddRabbitMqConsumer<TestMessage, TestConsumer>(options =>
        {
            options.QueueName = "test.queue";
            options.ExchangeName = "test.exchange";
            options.RoutingKey = "test.routing-key";
            options.PrefetchCount = 42;
            options.MaxConcurrency = 7;
        });

        using var provider = services.BuildServiceProvider();
        var registration = provider.GetRequiredService<RabbitConsumerRegistration<TestMessage, TestConsumer>>();

        Assert.Equal("test.queue", registration.Options.QueueName);
        Assert.Equal("test.exchange", registration.Options.ExchangeName);
        Assert.Equal("test.routing-key", registration.Options.RoutingKey);
        Assert.Equal(42, registration.Options.PrefetchCount);
        Assert.Equal(7, registration.Options.MaxConcurrency);
    }

    [Fact]
    public void AddRabbitMqConsumer_RegistersHostedService()
    {
        var services = new ServiceCollection();

        services.AddRabbitMqConsumer<TestMessage, TestConsumer>(options =>
        {
            options.QueueName = "test.queue";
        });

        Assert.Contains(
            services,
            x => x.ServiceType == typeof(IHostedService) &&
                 x.ImplementationType == typeof(RabbitMessageConsumerHostedService<TestMessage, TestConsumer>));
    }

    private sealed record TestMessage : RabbitMqMessage;

    private sealed class TestConsumer : IRabbitMessageConsumer<TestMessage>
    {
        public Task Consume(
            TestMessage message,
            RabbitConsumeContext context,
            CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
