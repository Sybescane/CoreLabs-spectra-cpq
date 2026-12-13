using System.Text.RegularExpressions;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

internal static class FormulaTokenPolicy
{
    private static readonly Regex Identifiers =
        new(@"\b[A-Za-z_][A-Za-z0-9_]*\b", RegexOptions.Compiled);

    private static readonly Regex StringLiterals =
        new(@"'[^']*'|""[^""]*""", RegexOptions.Compiled);

    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "if", "iif",
        "and", "or", "not",
        "min", "max", "round", "abs",
        "true", "false"
    };

    public static string[] GetIdentifiers(string formula)
    {
        var withoutStrings = StringLiterals.Replace(formula, string.Empty);

        return Identifiers.Matches(withoutStrings)
            .Select(m => m.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(x => !Keywords.Contains(x))
            .ToArray();
    }
}
