namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

public sealed record CommercialOfferTemplateDescriptor(
    string Id,
    string Name,
    string Description,
    string TemplatePath,
    PdfRenderOptions PdfOptions);
