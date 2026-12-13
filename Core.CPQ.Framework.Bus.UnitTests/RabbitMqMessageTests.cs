using Core.CPQ.Framework.Bus.RabbitMq.Messages;

namespace Core.CPQ.Framework.Bus.UnitTests;

public sealed class RabbitMqMessageTests
{
    [Fact]
    public void Constructor_SetsCorrelationIdToMessageIdByDefault()
    {
        var message = new TestRabbitMessage();

        Assert.NotEqual(Guid.Empty, message.MessageId);
        Assert.Equal(message.MessageId, message.CorrelationId);
    }

    [Fact]
    public void Init_CanOverrideCorrelationId()
    {
        var correlationId = Guid.NewGuid();

        var message = new TestRabbitMessage
        {
            CorrelationId = correlationId
        };

        Assert.Equal(correlationId, message.CorrelationId);
        Assert.NotEqual(Guid.Empty, message.MessageId);
    }

    private sealed record TestRabbitMessage : RabbitMqMessage;
}
