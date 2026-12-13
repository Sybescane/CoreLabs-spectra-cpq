namespace Core.CPQ.Framework.Persistence;

public abstract class Entity
{
    public Guid Id { get; init; } = Guid.NewGuid();
}

public abstract class CompanyEntity : Entity
{
    public Guid CompanyId { get; set; }
}

public interface IAuditable
{
    Audit AuditInfo { get; set; }
}

public class Audit
{
    public required DateTime CreatedAt { get; set; }
    public required string CreatedBy { get; set; }
    public required DateTime UpdatedAt { get; set; }
    public required string UpdatedBy { get; set; }
}