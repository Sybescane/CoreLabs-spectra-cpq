namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

public enum RabbitExceptionAction
{
    Retry,
    DeadLetter
}
