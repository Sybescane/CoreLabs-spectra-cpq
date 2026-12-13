namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

public interface IRabbitExceptionClassifier
{
    RabbitExceptionAction Classify(Exception exception);
}
