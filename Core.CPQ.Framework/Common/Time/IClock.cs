namespace Core.CPQ.Framework.Common.Time;

public interface IClock
{
    DateTime UtcNow { get; }
}
