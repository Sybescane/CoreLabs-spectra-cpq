using Core.CPQ.Framework.Results;

namespace Core.CPQ.ProductConfigurator.Contract.Errors;

public sealed record UnknownOrderTemplateFieldTypeError(string FieldType) : IErrorResult
{
    public string Code => "order_template_fields.type_unknown";

    public string Message => $"Unknown field type: {FieldType}";

    public ErrorType Type => ErrorType.Validation;

    public IReadOnlyDictionary<string, object?>? Metadata => new Dictionary<string, object?>
    {
        ["fieldType"] = FieldType
    };
}
