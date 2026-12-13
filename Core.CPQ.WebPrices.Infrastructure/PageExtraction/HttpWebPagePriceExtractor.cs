using System.Text;
using System.Text.RegularExpressions;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;

namespace Core.CPQ.WebPrices.Infrastructure.PageExtraction;

/// <summary>
/// Компонент извлечения цены со страницы источника.
/// </summary>
internal sealed class HttpWebPagePriceExtractor(HttpClient httpClient)
    : IWebPagePriceExtractor
{
    private static readonly TimeSpan PageTimeout = TimeSpan.FromSeconds(8);
    private const int MaxPageBytes = 2 * 1024 * 1024;

    static HttpWebPagePriceExtractor()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    /// <summary>
    /// Извлекает цену со страницы источника.
    /// </summary>
    public async Task<WebPagePriceExtractionResult> ExtractAsync(
        string url,
        CancellationToken ct = default)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(PageTimeout);

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            timeoutCts.Token);
        response.EnsureSuccessStatusCode();

        var bytes = await ReadLimitedContentAsync(response, timeoutCts.Token);
        var encoding = TryGetEncoding(response.Content.Headers.ContentType?.CharSet)
                       ?? TryGetEncoding(ExtractMetaCharset(bytes))
                       ?? Encoding.UTF8;
        var html = encoding.GetString(bytes);

        return HtmlPriceParser.Parse(html);
    }

    private static async Task<byte[]> ReadLimitedContentAsync(
        HttpResponseMessage response,
        CancellationToken ct)
    {
        var contentLength = response.Content.Headers.ContentLength;
        if (contentLength > MaxPageBytes)
            throw new InvalidOperationException($"Response body is too large: {contentLength} bytes.");

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];

        while (true)
        {
            var read = await stream.ReadAsync(chunk, ct);
            if (read == 0)
                return buffer.ToArray();

            if (buffer.Length + read > MaxPageBytes)
                throw new InvalidOperationException($"Response body exceeded {MaxPageBytes} bytes.");

            buffer.Write(chunk, 0, read);
        }
    }

    private static string? ExtractMetaCharset(byte[] bytes)
    {
        var htmlStart = Encoding.ASCII.GetString(bytes.AsSpan(0, Math.Min(bytes.Length, 4096)));
        var match = Regex.Match(
            htmlStart,
            @"<meta\b[^>]*(?:charset\s*=\s*[""']?(?<charset>[^""'\s/>]+)|content\s*=\s*[""'][^""']*charset\s*=\s*(?<charset>[^""'\s;/>]+))",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);

        return match.Success ? match.Groups["charset"].Value : null;
    }

    private static Encoding? TryGetEncoding(string? charset)
    {
        if (string.IsNullOrWhiteSpace(charset))
            return null;

        try
        {
            return Encoding.GetEncoding(charset.Trim('"'));
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException)
        {
            return null;
        }
    }
}
