using System.Text.RegularExpressions;

namespace Core.CPQ.ProductConfigurator.Domain.Orders;

public static class OrderTemplateNamePolicy
{
    public const string DefaultTemplateName = "Новый шаблон заказа";

    public static string GenerateUniqueName(
        IReadOnlyCollection<string> existingNames)
    {
        if (existingNames.Count == 0)
            return DefaultTemplateName;

        var maxIndex = 0;

        foreach (var name in existingNames)
        {
            if (name == DefaultTemplateName)
                continue;

            var suffix = name[DefaultTemplateName.Length..].Trim();

            if (int.TryParse(suffix, out var index))
                maxIndex = Math.Max(maxIndex, index);
        }

        return maxIndex == 0
            ? $"{DefaultTemplateName} 1"
            : $"{DefaultTemplateName} {maxIndex + 1}";
    }

    public static string GenerateCloneName(
        string sourceName,
        IReadOnlyCollection<string> existingNames)
    {
        var baseName = GetCloneNameSearchPrefix(sourceName);
        var prefix = $"{baseName} (копия)";
        var maxIndex = 0;

        foreach (var name in existingNames)
        {
            if (name == baseName)
                continue;

            if (name == prefix)
            {
                maxIndex = Math.Max(maxIndex, 1);
                continue;
            }

            if (!name.StartsWith(prefix + " ", StringComparison.Ordinal))
                continue;

            var suffix = name[prefix.Length..].Trim();

            if (int.TryParse(suffix, out var index))
                maxIndex = Math.Max(maxIndex, index);
        }

        return maxIndex == 0
            ? prefix
            : $"{prefix} {maxIndex + 1}";
    }

    public static string GetCloneNameSearchPrefix(string name)
    {
        var match = Regex.Match(
            name,
            @"^(.*?)( \((копия)\)( \d+)?)?$");

        return match.Success ? match.Groups[1].Value : name;
    }
}
