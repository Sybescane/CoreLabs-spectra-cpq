using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Results;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;
using Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;
using DomainPricingMode = Core.CPQ.ProductConfigurator.Domain.Products.PricingMode;
using DomainProductPricing = Core.CPQ.ProductConfigurator.Domain.Products.ProductPricing;
using DomainProductUnitOption = Core.CPQ.ProductConfigurator.Domain.Products.ProductUnitOption;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;

internal class ProductPricingService(
    IProductTemplateRepository templateRepo,
    IProductConfiguratorUnitOfWork uow,
    IFormulaSyntaxValidator formulaSyntaxValidator)
    : IProductPricingService
{
    public async Task<UpdateProductPricingResult> UpdatePricingAsync(
        Guid templateId,
        UpdateProductPricingRequest dto,
        CancellationToken ct)
    {
        if (dto.BasePrice < 0)
            return new NegativeBasePriceError();

        var template = await templateRepo.GetFull(templateId, ct);

        if (template is null)
            return new ProductPricingTemplateNotFoundError(templateId);

        var validationError = ValidatePricing(
            dto,
            template,
            formulaSyntaxValidator);

        if (validationError is not null)
            return validationError.Value;

        var pricingMode = ToDomain(dto.PricingMode);

        var pricing = new DomainProductPricing(
            dto.BasePrice,
            dto.UnitPriceFormula,
            pricingMode,
            (dto.UnitOptions ?? []).Select(o => DomainProductUnitOption.Create(
                o.UnitsPerPack,
                o.PackPrice)));

        await templateRepo.UpdatePricingAsync(templateId, pricing, ct);
        await uow.SaveChangesAsync(ct);

        return new Success();
    }

    public async Task<List<PricingVariableDto>> GetPricingVariables(
        Guid templateId,
        CancellationToken ct)
    {
        var template = await templateRepo.GetFull(templateId, ct)
                       ?? throw new NotFoundException("Template not found");

        return PricingVariableProvider.BuildAllowedVariables(template)
            .Select(x => new PricingVariableDto
            {
                Key = x.Key,
                Label = x.Label,
                Group = x.Group,
                Description = x.Description
            })
            .ToList();
    }

    // ─────────────────────────────

    private static UpdateProductPricingResult? ValidatePricing(
        UpdateProductPricingRequest dto,
        ProductTemplate template,
        IFormulaSyntaxValidator formulaSyntaxValidator)
    {
        switch (dto.PricingMode)
        {
            case PricingModeRequest.Simple:
                if (dto.BasePrice < 0)
                    return new NegativeBasePriceError();
                return null;

            case PricingModeRequest.Formula:
                var allowedVariables = PricingVariableProvider
                    .BuildAllowedVariables(template)
                    .Select(v => v.Key)
                    .ToList();

                return ValidateFormula(
                    dto.UnitPriceFormula,
                    allowedVariables,
                    formulaSyntaxValidator);

            case PricingModeRequest.PackagingOptimized:
                if (dto.UnitOptions is null || dto.UnitOptions.Count == 0)
                    return new PackagingOptionsRequiredError();

                foreach (var option in dto.UnitOptions)
                {
                    if (option.UnitsPerPack <= 0)
                        return new UnitsPerPackMustBePositiveError();

                    if (option.PackPrice < 0)
                        return new NegativePackPriceError();
                }

                return null;

            default:
                return new UnknownPricingModeError();
        }
    }

    private static UpdateProductPricingResult? ValidateFormula(
        string? formula,
        IReadOnlyCollection<string> allowedVariables,
        IFormulaSyntaxValidator formulaSyntaxValidator)
    {
        var validation = FormulaValidator.Validate(
            formula,
            allowedVariables);

        if (!validation.IsValid)
            return new InvalidPricingFormulaError(validation.Errors);

        var syntaxValidation = formulaSyntaxValidator.ValidateSyntax(formula!);

        if (!syntaxValidation.IsValid)
            return new InvalidPricingFormulaError(syntaxValidation.Errors);

        return null;
    }

    private static DomainPricingMode ToDomain(PricingModeRequest pricingMode)
    {
        return pricingMode switch
        {
            PricingModeRequest.Simple => DomainPricingMode.Simple,
            PricingModeRequest.Formula => DomainPricingMode.Formula,
            PricingModeRequest.PackagingOptimized => DomainPricingMode.PackagingOptimized,
            _ => throw new ValidationException("Неизвестный режим ценообразования.")
        };
    }
}
