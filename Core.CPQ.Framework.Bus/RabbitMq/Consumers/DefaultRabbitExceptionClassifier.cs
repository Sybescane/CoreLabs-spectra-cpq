namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

internal sealed class DefaultRabbitExceptionClassifier : IRabbitExceptionClassifier
{
    public RabbitExceptionAction Classify(Exception exception)
    {
        return exception switch
        {
            ArgumentException => RabbitExceptionAction.DeadLetter,
            FormatException => RabbitExceptionAction.DeadLetter,
            InvalidOperationException => RabbitExceptionAction.DeadLetter,
            _ => RabbitExceptionAction.Retry
        };
    }
}
