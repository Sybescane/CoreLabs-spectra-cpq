using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Domain.Fields;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class FieldValueEntity : CompanyEntity
{
    public FieldValueOwnerType OwnerType { get; set; }

    public Guid OwnerId { get; set; }

    public Guid? FormId { get; set; }

    public Guid FieldId { get; set; }

    public string? ValueString { get; set; }

    public double? ValueNumber { get; set; }

    public bool? ValueBool { get; set; }

    public DateTime? ValueDateTime { get; set; }

    public Guid? ValueGuid { get; set; }

    public string? ValueJson { get; set; }
}
