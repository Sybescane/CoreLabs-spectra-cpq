using Core.CPQ.Framework.Bus.RabbitMq.Consumers;

namespace Core.CPQ.Framework.Bus.UnitTests;

public sealed class RabbitConsumerOptionsTests
{
    [Fact]
    public void GetRoutingKey_WhenRoutingKeyIsNotConfigured_ReturnsQueueName()
    {
        var options = new RabbitConsumerOptions
        {
            QueueName = "orders.created"
        };

        Assert.Equal("orders.created", options.GetRoutingKey());
    }

    [Fact]
    public void GetRoutingKey_WhenRoutingKeyIsConfigured_ReturnsRoutingKey()
    {
        var options = new RabbitConsumerOptions
        {
            QueueName = "orders.created.queue",
            RoutingKey = "orders.created"
        };

        Assert.Equal("orders.created", options.GetRoutingKey());
    }

    [Fact]
    public void GetRetryQueueName_UsesRetryDelay_WhenRetryDelaysAreNotConfigured()
    {
        var options = new RabbitConsumerOptions
        {
            QueueName = "orders.created",
            RetryDelay = TimeSpan.FromSeconds(45)
        };

        Assert.Equal("orders.created.retry.45s", options.GetRetryQueueName(2));
    }

    [Fact]
    public void GetRetryQueueName_UsesAttemptSpecificDelay()
    {
        var options = new RabbitConsumerOptions
        {
            QueueName = "orders.created",
            RetryDelays =
            [
                TimeSpan.FromSeconds(30),
                TimeSpan.FromMinutes(2),
                TimeSpan.FromMinutes(10)
            ]
        };

        Assert.Equal("orders.created.retry.120s", options.GetRetryQueueName(2));
        Assert.Equal("orders.created.retry.600s", options.GetRetryQueueName(10));
    }

    [Fact]
    public void GetDeadLetterQueueName_WhenNotConfigured_AppendsDlqSuffix()
    {
        var options = new RabbitConsumerOptions
        {
            QueueName = "orders.created"
        };

        Assert.Equal("orders.created.dlq", options.GetDeadLetterQueueName());
    }
}
