using Core.CPQ.Framework.Results;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Errors;

namespace Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;

public interface IProductPricingService
{
    Task<UpdateProductPricingResult> UpdatePricingAsync(
        Guid templateId,
        UpdateProductPricingRequest dto,
        CancellationToken ct);

    Task<List<PricingVariableDto>> GetPricingVariables(
        Guid templateId,
        CancellationToken ct);
}

public union UpdateProductPricingResult(
    Success,
    ProductPricingTemplateNotFoundError,
    NegativeBasePriceError,
    InvalidPricingFormulaError,
    PackagingOptionsRequiredError,
    UnitsPerPackMustBePositiveError,
    NegativePackPriceError,
    UnknownPricingModeError);
