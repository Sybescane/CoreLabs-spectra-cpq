using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;
using Microsoft.Playwright;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Reports.CommercialOffers;

internal sealed class PlaywrightPdfRenderer : IPdfRenderer
{
    public async Task<byte[]> RenderAsync(
        string html,
        PdfRenderOptions options,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = true
            });

        var page = await browser.NewPageAsync();

        await page.SetContentAsync(
            html,
            new PageSetContentOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle
            });

        ct.ThrowIfCancellationRequested();

        var margin = options.Margin;

        return await page.PdfAsync(
            new PagePdfOptions
            {
                Format = options.Format,
                PrintBackground = options.PrintBackground,
                Margin = margin is null
                    ? null
                    : new Margin
                    {
                        Top = margin.Top,
                        Bottom = margin.Bottom,
                        Left = margin.Left,
                        Right = margin.Right
                    }
            });
    }
}
