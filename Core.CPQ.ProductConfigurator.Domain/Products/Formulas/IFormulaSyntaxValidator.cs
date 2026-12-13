namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public interface IFormulaSyntaxValidator
{
    FormulaValidationResult ValidateSyntax(string formula);
}
