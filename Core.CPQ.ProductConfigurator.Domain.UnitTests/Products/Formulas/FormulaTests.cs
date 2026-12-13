using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products.Formulas;

public class FormulaTests
{
    [Fact]
    public void FormulaValidator_WithAllowedVariables_ReturnsSuccess()
    {
        var result = FormulaValidator.Validate(
            "quantity * basePrice + if(width > 10, 1, 0)",
            ["quantity", "basePrice", "width"]);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(null, "Формула не может быть пустой.")]
    [InlineData("", "Формула не может быть пустой.")]
    [InlineData("quantity # 2", "Формула содержит недопустимые символы.")]
    [InlineData("10,5 + quantity", "Используйте точку для дробных чисел.")]
    [InlineData("ширина + 1", "Кириллица допускается только внутри строк.")]
    [InlineData("quantity + unknown", "Неизвестные переменные: unknown")]
    public void FormulaValidator_WithInvalidFormula_ReturnsFailure(
        string? formula,
        string expectedError)
    {
        var result = FormulaValidator.Validate(
            formula,
            ["quantity"]);

        Assert.False(result.IsValid);
        Assert.Equal([expectedError], result.Errors);
    }

    [Fact]
    public void FormulaValidator_AllowsCyrillicInsideStringLiterals()
    {
        var result = FormulaValidator.Validate(
            "if(quantity > 0, 'Ширина', \"Высота\")",
            ["quantity"]);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void FormulaSyntaxValidator_WithValidFormula_ReturnsSuccess()
    {
        var result = new FormulaSyntaxValidator().ValidateSyntax("quantity * 2");

        Assert.True(result.IsValid);
    }

    [Fact]
    public void FormulaEvaluator_WithBlankFormula_ReturnsEmpty()
    {
        var result = new FormulaEvaluator().Evaluate(" ", FormulaVariables.Empty);

        Assert.Equal(FormulaEvaluationResult.Empty, result);
    }

    [Fact]
    public void FormulaEvaluator_WithValidFormula_ReturnsCalculatedValue()
    {
        var variables = FormulaVariables.Empty
            .With("quantity", 3)
            .With("basePrice", 10);

        var result = new FormulaEvaluator().Evaluate(
            "quantity * basePrice",
            variables);

        Assert.True(result.IsSuccess);
        Assert.Equal(30, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void FormulaEvaluator_WithInvalidFormula_ReturnsFailure()
    {
        var result = new FormulaEvaluator().Evaluate(
            "missing + ",
            FormulaVariables.Empty);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void MissingVariableDetector_ReturnsMissingVariablesIgnoringKeywordsAndStrings()
    {
        var variables = FormulaVariables.Empty.With("quantity", 2);

        var result = MissingVariableDetector.Detect(
            "if(quantity > 0, missing + max(1, 2), 'ignored')",
            variables);

        Assert.Equal(["missing"], result);
    }

    [Fact]
    public void FormulaValidationResult_Fail_CreatesFailureWithErrors()
    {
        var result = FormulaValidationResult.Fail("first", "second");

        Assert.False(result.IsValid);
        Assert.Equal(["first", "second"], result.Errors);
    }
}
