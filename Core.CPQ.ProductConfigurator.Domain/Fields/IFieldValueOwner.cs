namespace Core.CPQ.ProductConfigurator.Domain.Fields;

public interface IFieldValueOwner
{
    Guid Id { get; }

    Guid CompanyId { get; }

    FieldValueOwnerType FieldValueOwnerType { get; }
}
