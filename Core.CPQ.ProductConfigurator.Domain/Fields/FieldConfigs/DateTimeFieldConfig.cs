namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

public class DateTimeFieldConfig : FieldConfig
{
    // public  DateTime StartDate  { get; set; } = DateTime.UtcNow;
    // public DateTime EndDate { get; set; } = DateTime.UtcNow.AddHours(1);
    public override FieldType Type => FieldType.Date;

    public override object? GetDefaultValue()
    {
        return DateTime.UtcNow;
    }
}