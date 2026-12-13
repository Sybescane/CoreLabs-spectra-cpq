using System.Text.RegularExpressions;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public static class FormulaValidator
{
    private static readonly Regex AllowedChars =
        new(@"^[0-9A-Za-zА-Яа-яЁё_().,+\-*/<>=!""' \t\r\n]*$",
            RegexOptions.Compiled);

    private static readonly Regex StringLiterals =
        new(@"'[^']*'|""[^""]*""", RegexOptions.Compiled);

    private static readonly Regex Cyrillic =
        new(@"[А-Яа-яЁё]", RegexOptions.Compiled);

    public static FormulaValidationResult Validate(
        string? formula,
        IReadOnlyCollection<string> allowedVariables)
    {
        if (string.IsNullOrWhiteSpace(formula))
            return FormulaValidationResult.Fail("Формула не может быть пустой.");

        if (!AllowedChars.IsMatch(formula))
            return FormulaValidationResult.Fail("Формула содержит недопустимые символы.");

        if (Regex.IsMatch(formula, @"\d+,\d+"))
            return FormulaValidationResult.Fail("Используйте точку для дробных чисел.");

        var withoutStrings = StringLiterals.Replace(formula, string.Empty);

        if (Cyrillic.IsMatch(withoutStrings))
            return FormulaValidationResult.Fail("Кириллица допускается только внутри строк.");

        var allowed = allowedVariables.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var unknown = FormulaTokenPolicy.GetIdentifiers(withoutStrings)
            .Where(x => !allowed.Contains(x))
            .ToArray();

        return unknown.Length == 0
            ? FormulaValidationResult.Success
            : FormulaValidationResult.Fail($"Неизвестные переменные: {string.Join(", ", unknown)}");
    }
}
