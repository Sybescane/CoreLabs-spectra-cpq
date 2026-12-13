using Core.CPQ.Framework.Results;

namespace Core.CPQ.ProductConfigurator.Contract.Errors;

public sealed record OrderTemplateNotFoundError(Guid TemplateId) : IErrorResult
{
    public string Code => "order_templates.not_found";

    public string Message => "Order template not found.";

    public ErrorType Type => ErrorType.NotFound;

    public IReadOnlyDictionary<string, object?>? Metadata => new Dictionary<string, object?>
    {
        ["templateId"] = TemplateId
    };
}

public sealed record OrderTemplateAccessForbiddenError(Guid TemplateId) : IErrorResult
{
    public string Code => "order_templates.access_forbidden";

    public string Message => "Access to order template is forbidden.";

    public ErrorType Type => ErrorType.Forbidden;

    public IReadOnlyDictionary<string, object?>? Metadata => new Dictionary<string, object?>
    {
        ["templateId"] = TemplateId
    };
}
