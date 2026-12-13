namespace Core.CPQ.Framework.Common;

public abstract class DomainEntity
{
    public Guid Id { get; protected set; }

    protected DomainEntity()
    {
    }

    protected DomainEntity(Guid id)
    {
        Id = id;
    }
}