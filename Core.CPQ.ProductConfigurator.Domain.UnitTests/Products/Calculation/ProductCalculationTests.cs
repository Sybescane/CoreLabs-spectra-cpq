using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Calculation;
using Core.CPQ.ProductConfigurator.Domain.Products.Dependencies;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products.Calculation;

public class ProductCalculationTests
{
    private readonly ProductPriceCalculator _priceCalculator = new([new SimplePricingStrategy()]);

    [Fact]
    public void ProductSetCalculator_WithValidProducts_ReturnsCalculatedProducts()
    {
        var sourceTemplateId = Guid.NewGuid();
        var targetTemplate = CreateTemplate(basePrice: 5);
        var dependencyRule = ProductDependencyRule.Create(
            sourceTemplateId,
            targetTemplate.Id,
            "quantity + 1",
            conditionFormula: null);
        var sourceTemplate = CreateTemplate(
            id: sourceTemplateId,
            basePrice: 10,
            dependencyRules: [dependencyRule]);
        var product = DomainTestData.Product(
            productTemplateId: sourceTemplate.Id,
            quantity: 2);
        var calculator = CreateProductSetCalculator();

        var result = calculator.Calculate(
            [product],
            [sourceTemplate, targetTemplate],
            []);

        var productResult = Assert.Single(result.Products);
        Assert.Equal(product, productResult.Product);
        Assert.Equal(sourceTemplate, productResult.Template);
        Assert.True(productResult.Price.IsCalculated);
        Assert.Equal(20, productResult.Price.TotalPrice);

        var related = Assert.Single(productResult.RelatedProducts);
        Assert.Equal(dependencyRule.Id, related.RuleId);
        Assert.Equal(targetTemplate, related.Template);
        Assert.Equal(3, related.Quantity);
        Assert.Equal(15, related.Price.TotalPrice);
    }

    [Theory]
    [InlineData("products")]
    [InlineData("templates")]
    [InlineData("fieldValues")]
    public void ProductSetCalculator_WithNullArgument_ThrowsArgumentNullException(string nullArgument)
    {
        var template = CreateTemplate();
        var product = DomainTestData.Product(productTemplateId: template.Id);
        var calculator = CreateProductSetCalculator();

        var ex = Assert.Throws<ArgumentNullException>(() =>
            calculator.Calculate(
                nullArgument == "products" ? null! : [product],
                nullArgument == "templates" ? null! : [template],
                nullArgument == "fieldValues" ? null! : []));

        Assert.Equal(nullArgument, ex.ParamName);
    }

    [Fact]
    public void ProductSetCalculator_WithMissingTemplate_ThrowsInvalidOperationException()
    {
        var product = DomainTestData.Product();
        var calculator = CreateProductSetCalculator();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            calculator.Calculate([product], [], []));

        Assert.Equal($"Product template {product.ProductTemplateId} not found", ex.Message);
    }

    [Fact]
    public void ProductSetCalculator_WithFieldValueForAnotherOwnerType_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        var product = DomainTestData.Product(productTemplateId: template.Id);
        var fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Order,
            product.Id,
            TestIds.FieldId);
        var calculator = CreateProductSetCalculator();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            calculator.Calculate([product], [template], [fieldValue]));

        Assert.Equal("Field value does not belong to product", ex.Message);
    }

    [Fact]
    public void ProductSetCalculator_WithFieldValueForAnotherProduct_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        var product = DomainTestData.Product(productTemplateId: template.Id);
        var fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Product,
            Guid.NewGuid(),
            TestIds.FieldId);
        var calculator = CreateProductSetCalculator();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            calculator.Calculate([product], [template], [fieldValue]));

        Assert.Equal("Field value belongs to another product", ex.Message);
    }

    [Fact]
    public void ProductSetCalculator_WithFieldValueFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        var product = DomainTestData.Product(productTemplateId: template.Id);
        var fieldValue = FieldValue.Create(
            TestIds.AnotherCompanyId,
            FieldValueOwnerType.Product,
            product.Id,
            TestIds.FieldId);
        var calculator = CreateProductSetCalculator();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            calculator.Calculate([product], [template], [fieldValue]));

        Assert.Equal("Field value belongs to another company", ex.Message);
    }

    [Fact]
    public void ProductDependencyResolver_WithNoRules_ReturnsEmptyCollection()
    {
        var resolver = CreateDependencyResolver();
        var template = CreateTemplate();
        var context = new PricingCalculationContext(
            template.Pricing,
            Quantity: 2,
            FormulaVariables.Empty);

        var result = resolver.Resolve(
            template,
            context,
            new Dictionary<Guid, ProductTemplate> { [template.Id] = template });

        Assert.Empty(result);
    }

    [Theory]
    [InlineData("sourceTemplate")]
    [InlineData("sourceContext")]
    [InlineData("templatesById")]
    public void ProductDependencyResolver_WithNullArgument_ThrowsArgumentNullException(string nullArgument)
    {
        var resolver = CreateDependencyResolver();
        var template = CreateTemplate();
        var context = new PricingCalculationContext(
            template.Pricing,
            Quantity: 2,
            FormulaVariables.Empty);
        var templatesById = new Dictionary<Guid, ProductTemplate> { [template.Id] = template };

        var ex = Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(
                nullArgument == "sourceTemplate" ? null! : template,
                nullArgument == "sourceContext" ? null! : context,
                nullArgument == "templatesById" ? null! : templatesById));

        Assert.Equal(nullArgument, ex.ParamName);
    }

    [Fact]
    public void ProductDependencyResolver_WithRuleFromAnotherTemplate_ThrowsInvalidOperationException()
    {
        var resolver = CreateDependencyResolver();
        var sourceTemplate = CreateTemplate(
            dependencyRules:
            [
                ProductDependencyRule.Create(
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    "1",
                    null)
            ]);
        var context = new PricingCalculationContext(
            sourceTemplate.Pricing,
            Quantity: 1,
            FormulaVariables.Empty);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(
                sourceTemplate,
                context,
                new Dictionary<Guid, ProductTemplate> { [sourceTemplate.Id] = sourceTemplate }));

        Assert.Equal("Dependency rule belongs to another product template", ex.Message);
    }

    [Fact]
    public void ProductDependencyResolver_WithMissingTargetTemplate_ThrowsInvalidOperationException()
    {
        var resolver = CreateDependencyResolver();
        var sourceTemplateId = Guid.NewGuid();
        var rule = ProductDependencyRule.Create(
            sourceTemplateId,
            Guid.NewGuid(),
            "1",
            null);
        var sourceTemplate = CreateTemplate(id: sourceTemplateId, dependencyRules: [rule]);
        var context = new PricingCalculationContext(
            sourceTemplate.Pricing,
            Quantity: 1,
            FormulaVariables.Empty);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(
                sourceTemplate,
                context,
                new Dictionary<Guid, ProductTemplate> { [sourceTemplate.Id] = sourceTemplate }));

        Assert.Equal($"Target product template {rule.TargetProductTemplateId} not found", ex.Message);
    }

    [Fact]
    public void ProductDependencyResolver_WithFailedOrZeroQuantity_SkipsRelatedProduct()
    {
        var resolver = CreateDependencyResolver();
        var sourceTemplateId = Guid.NewGuid();
        var targetTemplate = CreateTemplate();
        var missingVariableRule = ProductDependencyRule.Create(
            sourceTemplateId,
            targetTemplate.Id,
            "missing + 1",
            null);
        var zeroRule = ProductDependencyRule.Create(
            sourceTemplateId,
            targetTemplate.Id,
            "0",
            null);
        var sourceTemplate = CreateTemplate(
            id: sourceTemplateId,
            dependencyRules: [missingVariableRule, zeroRule]);
        var context = new PricingCalculationContext(
            sourceTemplate.Pricing,
            Quantity: 1,
            FormulaVariables.Empty);

        var result = resolver.Resolve(
            sourceTemplate,
            context,
            new Dictionary<Guid, ProductTemplate>
            {
                [sourceTemplate.Id] = sourceTemplate,
                [targetTemplate.Id] = targetTemplate
            });

        Assert.Empty(result);
    }

    [Fact]
    public void ProductDependencyTemplateSelector_ReturnsDistinctTargetsExceptExcluded()
    {
        var firstTargetId = Guid.NewGuid();
        var secondTargetId = Guid.NewGuid();
        var firstTemplateId = Guid.NewGuid();
        var secondTemplateId = Guid.NewGuid();
        var firstTemplate = CreateTemplate(
            id: firstTemplateId,
            dependencyRules:
            [
                ProductDependencyRule.Create(firstTemplateId, firstTargetId, "1", null),
                ProductDependencyRule.Create(firstTemplateId, firstTargetId, "2", null)
            ]);
        var secondTemplate = CreateTemplate(
            id: secondTemplateId,
            dependencyRules:
            [
                ProductDependencyRule.Create(secondTemplateId, secondTargetId, "1", null)
            ]);

        var result = ProductDependencyTemplateSelector.GetRequiredTargetTemplateIds(
            [firstTemplate, secondTemplate],
            [secondTargetId]);

        Assert.Equal([firstTargetId], result);
    }

    [Theory]
    [InlineData("templates")]
    [InlineData("excludedTemplateIds")]
    public void ProductDependencyTemplateSelector_WithNullArgument_ThrowsArgumentNullException(string nullArgument)
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            ProductDependencyTemplateSelector.GetRequiredTargetTemplateIds(
                nullArgument == "templates" ? null! : [],
                nullArgument == "excludedTemplateIds" ? null! : []));

        Assert.Equal(nullArgument, ex.ParamName);
    }

    [Fact]
    public void DependencyQuantityCalculator_EvaluateQuantity_UsesConditionAndQuantityFormula()
    {
        var calculator = new DependencyQuantityCalculator(new FormulaEvaluator());
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "quantity + 2",
            "basePrice - 5");
        var variables = FormulaVariables.Empty.WithBaseVariables(quantity: 3, basePrice: 10);

        var result = calculator.EvaluateQuantity(rule, variables);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Quantity);
        Assert.Null(result.Error);
    }

    [Fact]
    public void DependencyQuantityCalculator_EvaluateQuantity_WithFalseCondition_ReturnsZero()
    {
        var calculator = new DependencyQuantityCalculator(new FormulaEvaluator());
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "quantity + 2",
            "0");

        var result = calculator.EvaluateQuantity(rule, FormulaVariables.Empty.With("quantity", 3));

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Quantity);
    }

    [Fact]
    public void DependencyQuantityCalculator_EvaluateQuantity_WithMissingVariable_ReturnsFailure()
    {
        var calculator = new DependencyQuantityCalculator(new FormulaEvaluator());
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "missing + 1",
            null);

        var result = calculator.EvaluateQuantity(rule, FormulaVariables.Empty);

        Assert.False(result.IsSuccess);
        Assert.Equal("Недостаточно данных: missing", result.Error);
    }

    [Fact]
    public void DependencyQuantityCalculator_EvaluateCondition_WithoutCondition_ReturnsSuccess()
    {
        var calculator = new DependencyQuantityCalculator(new FormulaEvaluator());
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "1",
            null);

        var result = calculator.EvaluateCondition(rule, FormulaVariables.Empty);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Quantity);
    }

    [Fact]
    public void DependencyCalculationResult_FactoryMethods_CreateSuccessAndFailure()
    {
        var success = DependencyCalculationResult.Success(2);
        var failure = DependencyCalculationResult.Fail("error");

        Assert.True(success.IsSuccess);
        Assert.Equal(2, success.Quantity);
        Assert.Null(success.Error);
        Assert.False(failure.IsSuccess);
        Assert.Equal(0, failure.Quantity);
        Assert.Equal("error", failure.Error);
    }

    private ProductSetCalculator CreateProductSetCalculator()
    {
        return new ProductSetCalculator(
            new ProductPricingContextFactory(),
            _priceCalculator,
            CreateDependencyResolver());
    }

    private ProductDependencyResolver CreateDependencyResolver()
    {
        return new ProductDependencyResolver(
            new DependencyQuantityCalculator(new FormulaEvaluator()),
            _priceCalculator);
    }

    private static ProductTemplate CreateTemplate(
        Guid? id = null,
        double basePrice = 10,
        IEnumerable<ProductDependencyRule>? dependencyRules = null)
    {
        return DomainTestData.ProductTemplate(
            id: id ?? Guid.NewGuid(),
            pricing: new ProductPricing(basePrice, null, PricingMode.Simple),
            dependencyRules: dependencyRules);
    }
}
