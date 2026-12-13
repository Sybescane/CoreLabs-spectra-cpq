using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;

public interface ICommercialOfferTemplateCatalog
{
    IReadOnlyCollection<CommercialOfferTemplateDescriptor> GetAll();

    CommercialOfferTemplateDescriptor GetById(string templateId);
}
