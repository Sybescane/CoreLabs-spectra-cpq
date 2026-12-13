namespace Core.CPQ.Framework.Persistence;

public class UniqueConstraintViolationException : Exception
{
    public UniqueConstraintViolationException(string? constraintName, Exception innerException)
        : base(
            constraintName is null
                ? "Unique constraint violation."
                : $"Unique constraint '{constraintName}' was violated.",
            innerException)
    {
        ConstraintName = constraintName;
    }

    public string? ConstraintName { get; }
}
