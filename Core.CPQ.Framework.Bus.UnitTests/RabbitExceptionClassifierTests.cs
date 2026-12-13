using Core.CPQ.Framework.Bus.RabbitMq.Consumers;

namespace Core.CPQ.Framework.Bus.UnitTests;

public sealed class RabbitExceptionClassifierTests
{
    [Theory]
    [InlineData(typeof(ArgumentException))]
    [InlineData(typeof(FormatException))]
    [InlineData(typeof(InvalidOperationException))]
    public void Classify_ForNonRetryableExceptions_ReturnsDeadLetter(Type exceptionType)
    {
        var classifier = new DefaultRabbitExceptionClassifier();
        var exception = (Exception)Activator.CreateInstance(exceptionType, "bad message")!;

        var result = classifier.Classify(exception);

        Assert.Equal(RabbitExceptionAction.DeadLetter, result);
    }

    [Fact]
    public void Classify_ForUnknownException_ReturnsRetry()
    {
        var classifier = new DefaultRabbitExceptionClassifier();

        var result = classifier.Classify(new TimeoutException("temporary"));

        Assert.Equal(RabbitExceptionAction.Retry, result);
    }
}
