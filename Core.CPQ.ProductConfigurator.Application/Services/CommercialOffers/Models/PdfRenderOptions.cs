namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

public sealed record PdfRenderOptions(
    string Format = "A4",
    bool PrintBackground = true,
    PdfMarginOptions? Margin = null);

public sealed record PdfMarginOptions(
    string Top,
    string Bottom,
    string Left,
    string Right);
