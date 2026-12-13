using System.Text;
using Core.CPQ.Framework.Bus.RabbitMq.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RabbitMQ.Client;

namespace Core.CPQ.Framework.Bus.UnitTests;

public sealed class RabbitMQServiceTests
{
    [Fact]
    public async Task PublishJsonAsync_PublishesOriginalJsonBody()
    {
        var channel = new Mock<IChannel>();
        ReadOnlyMemory<byte> publishedBody = default;
        IReadOnlyBasicProperties? publishedProperties = null;

        channel
            .Setup(x => x.BasicPublishAsync(
                "test.exchange",
                "test.routing-key",
                true,
                It.IsAny<BasicProperties>(),
                It.IsAny<ReadOnlyMemory<byte>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, bool, BasicProperties, ReadOnlyMemory<byte>, CancellationToken>(
                (_, _, _, properties, body, _) =>
                {
                    publishedProperties = properties;
                    publishedBody = body;
                })
            .Returns(ValueTask.CompletedTask);

        var connection = new Mock<IConnection>();
        connection
            .Setup(x => x.CreateChannelAsync(
                It.IsAny<CreateChannelOptions?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(channel.Object);

        var service = new RabbitMQService(connection.Object, NullLogger<RabbitMQService>.Instance);
        const string json = "{\"value\":\"test\"}";

        await service.PublishJsonAsync(
            "test.exchange",
            "test.routing-key",
            json,
            messageId: "message-id",
            correlationId: "correlation-id");

        Assert.Equal(json, Encoding.UTF8.GetString(publishedBody.Span));
        Assert.Equal("application/json", publishedProperties?.ContentType);
        Assert.Equal("message-id", publishedProperties?.MessageId);
        Assert.Equal("correlation-id", publishedProperties?.CorrelationId);
        Assert.True(publishedProperties?.Persistent);
    }
}
