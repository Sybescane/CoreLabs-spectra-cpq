namespace Core.CPQ.ProductConfigurator.Application.Configurator.Common;

public static class StringNormalization
{
    public static string NormalizeOption(string value)
    {
        return string.Join(
            " ",
            value
                .Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        );
    }
}