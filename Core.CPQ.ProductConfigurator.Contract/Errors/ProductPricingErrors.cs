using Core.CPQ.Framework.Results;

namespace Core.CPQ.ProductConfigurator.Contract.Errors;

public sealed record ProductPricingTemplateNotFoundError(Guid TemplateId) : IErrorResult
{
    public string Code => "product_templates.not_found";

    public string Message => $"Шаблон продукта {TemplateId} не найден";

    public ErrorType Type => ErrorType.NotFound;
}

public sealed record NegativeBasePriceError : IErrorResult
{
    public string Code => "product_pricing.base_price_negative";

    public string Message => "BasePrice не может быть отрицательным.";

    public ErrorType Type => ErrorType.Validation;
}

public sealed record InvalidPricingFormulaError(IReadOnlyCollection<string> Errors) : IErrorResult
{
    public string Code => "product_pricing.formula_invalid";

    public string Message => string.Join(", ", Errors);

    public ErrorType Type => ErrorType.Validation;
}

public sealed record PackagingOptionsRequiredError : IErrorResult
{
    public string Code => "product_pricing.packaging_options_required";

    public string Message => "Необходимо указать хотя бы одну упаковку.";

    public ErrorType Type => ErrorType.Validation;
}

public sealed record UnitsPerPackMustBePositiveError : IErrorResult
{
    public string Code => "product_pricing.units_per_pack_not_positive";

    public string Message => "UnitsPerPack должно быть больше 0.";

    public ErrorType Type => ErrorType.Validation;
}

public sealed record NegativePackPriceError : IErrorResult
{
    public string Code => "product_pricing.pack_price_negative";

    public string Message => "PackPrice не может быть отрицательной.";

    public ErrorType Type => ErrorType.Validation;
}

public sealed record UnknownPricingModeError : IErrorResult
{
    public string Code => "product_pricing.mode_unknown";

    public string Message => "Неизвестный режим ценообразования.";

    public ErrorType Type => ErrorType.Validation;
}
