using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент выбора правила или стратегии WebPrices.
/// </summary>
internal sealed class DefaultWebPriceSourcePriorityResolver(
    IOptions<WebPriceSourcePriorityOptions> options)
    : IWebPriceSourcePriorityResolver
{
    /// <summary>
    /// Определяет подходящее правило, режим или стратегию WebPrices.
    /// </summary>
    public WebPriceSourcePriority Resolve(string sourceDomain, string sourceUrl)
    {
        var host = NormalizeHost(sourceDomain);
        if (string.IsNullOrWhiteSpace(host))
            host = NormalizeHost(sourceUrl);

        if (string.IsNullOrWhiteSpace(host))
            return WebPriceSourcePriority.None;

        var rule = options.Value.Rules
            .Where(x => x.Priority > 0)
            .Select(x => new
            {
                Rule = x,
                Domain = NormalizeHost(x.Domain)
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.Domain) && Matches(host, x.Domain))
            .OrderByDescending(x => x.Rule.Priority)
            .ThenByDescending(x => x.Domain.Length)
            .FirstOrDefault();

        if (rule is null)
            return WebPriceSourcePriority.None;

        var reason = string.IsNullOrWhiteSpace(rule.Rule.Reason)
            ? $"Приоритетный источник: {rule.Domain}"
            : rule.Rule.Reason;

        return new WebPriceSourcePriority(rule.Rule.Priority, reason);
    }

    private static bool Matches(string host, string ruleDomain)
    {
        return host.Equals(ruleDomain, StringComparison.OrdinalIgnoreCase) ||
               host.EndsWith($".{ruleDomain}", StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeHost(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var normalized = value.Trim().TrimEnd('.').ToLowerInvariant();
        if (Uri.TryCreate(normalized, UriKind.Absolute, out var uri))
            normalized = uri.Host;

        return normalized.StartsWith("www.", StringComparison.OrdinalIgnoreCase)
            ? normalized[4..]
            : normalized;
    }
}
