namespace Core.CPQ.ProductConfigurator.Contract.Dto.CommercialOffers;

public sealed record GenerateCommercialOfferRequest(
    string TemplateId = "classic");
