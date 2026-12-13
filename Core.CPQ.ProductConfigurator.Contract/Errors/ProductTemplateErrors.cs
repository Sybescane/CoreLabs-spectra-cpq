using Core.CPQ.Framework.Results;

namespace Core.CPQ.ProductConfigurator.Contract.Errors;

public sealed record ProductTemplateNotFoundError(Guid TemplateId) : IErrorResult
{
    public string Code => "product_templates.not_found";

    public string Message => "Product template not found.";

    public ErrorType Type => ErrorType.NotFound;

    public IReadOnlyDictionary<string, object?>? Metadata => new Dictionary<string, object?>
    {
        ["templateId"] = TemplateId
    };
}

public sealed record ProductTemplateAccessForbiddenError(Guid TemplateId) : IErrorResult
{
    public string Code => "product_templates.access_forbidden";

    public string Message => "Access to product template is forbidden.";

    public ErrorType Type => ErrorType.Forbidden;

    public IReadOnlyDictionary<string, object?>? Metadata => new Dictionary<string, object?>
    {
        ["templateId"] = TemplateId
    };
}
