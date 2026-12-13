namespace Core.CPQ.Framework.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException() { }
    
    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string message, Exception innerException)
        : base(message, innerException) { }

    public NotFoundException(Type type, object id)
        : base($"{type.Name} not found (id: {id})") { }

    public static NotFoundException For<T>(object id)
        => new(typeof(T), id);
}

public class NotFoundException<T> : NotFoundException
{
    public NotFoundException(object id)
        : base(typeof(T), id) { }
}