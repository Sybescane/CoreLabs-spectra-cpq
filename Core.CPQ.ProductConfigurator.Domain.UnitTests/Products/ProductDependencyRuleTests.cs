using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products;

public class ProductDependencyRuleTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<ProductDependencyRule>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesRuleAndTrimsFormulas()
    {
        var productTemplateId = Guid.NewGuid();
        var targetTemplateId = Guid.NewGuid();

        var rule = ProductDependencyRule.Create(
            productTemplateId,
            targetTemplateId,
            " quantity + 1 ",
            " quantity > 0 ");

        Assert.NotEqual(Guid.Empty, rule.Id);
        Assert.Equal(productTemplateId, rule.ProductTemplateId);
        Assert.Equal(targetTemplateId, rule.TargetProductTemplateId);
        Assert.Equal("quantity + 1", rule.QuantityFormula);
        Assert.Equal("quantity > 0", rule.ConditionFormula);
    }

    [Fact]
    public void Create_WithBlankConditionFormula_SetsConditionFormulaToNull()
    {
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "1",
            "   ");

        Assert.Null(rule.ConditionFormula);
    }

    [Theory]
    [MemberData(nameof(InvalidCreateArguments))]
    public void Create_WithInvalidArguments_ThrowsArgumentException(
        Guid productTemplateId,
        Guid targetProductTemplateId,
        string quantityFormula,
        string expectedMessage)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            ProductDependencyRule.Create(
                productTemplateId,
                targetProductTemplateId,
                quantityFormula,
                null));

        Assert.Equal(expectedMessage, ex.Message);
    }

    public static TheoryData<Guid, Guid, string, string> InvalidCreateArguments()
    {
        return new TheoryData<Guid, Guid, string, string>
        {
            { Guid.Empty, Guid.NewGuid(), "1", "Product template id is empty" },
            { Guid.NewGuid(), Guid.Empty, "1", "Target product template id is empty" },
            { Guid.NewGuid(), Guid.NewGuid(), "", "Quantity formula is empty" },
            { Guid.NewGuid(), Guid.NewGuid(), "   ", "Quantity formula is empty" }
        };
    }

    [Fact]
    public void Restore_WithValues_RestoresRule()
    {
        var id = Guid.NewGuid();
        var productTemplateId = Guid.NewGuid();
        var targetTemplateId = Guid.NewGuid();

        var rule = ProductDependencyRule.Restore(
            id,
            productTemplateId,
            targetTemplateId,
            "2",
            null);

        Assert.Equal(id, rule.Id);
        Assert.Equal(productTemplateId, rule.ProductTemplateId);
        Assert.Equal(targetTemplateId, rule.TargetProductTemplateId);
        Assert.Equal("2", rule.QuantityFormula);
        Assert.Null(rule.ConditionFormula);
    }

    [Fact]
    public void ChangeQuantityFormula_WithValidFormula_UpdatesFormula()
    {
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "1",
            null);

        rule.ChangeQuantityFormula(" quantity * 2 ");

        Assert.Equal("quantity * 2", rule.QuantityFormula);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeQuantityFormula_WithBlankFormula_ThrowsArgumentException(string? formula)
    {
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "1",
            null);

        var ex = Assert.Throws<ArgumentException>(() =>
            rule.ChangeQuantityFormula(formula!));

        Assert.Equal("Quantity formula is empty", ex.Message);
    }

    [Fact]
    public void ChangeConditionFormula_WithValue_TrimsFormula()
    {
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "1",
            null);

        rule.ChangeConditionFormula(" quantity > 1 ");

        Assert.Equal("quantity > 1", rule.ConditionFormula);
    }

    [Fact]
    public void ChangeConditionFormula_WithBlankValue_SetsFormulaToNull()
    {
        var rule = ProductDependencyRule.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "1",
            "quantity > 0");

        rule.ChangeConditionFormula(" ");

        Assert.Null(rule.ConditionFormula);
    }
}
