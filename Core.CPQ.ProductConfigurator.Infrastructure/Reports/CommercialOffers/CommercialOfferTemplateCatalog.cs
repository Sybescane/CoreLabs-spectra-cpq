using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Reports.CommercialOffers;

internal sealed class CommercialOfferTemplateCatalog : ICommercialOfferTemplateCatalog
{
    private static readonly PdfMarginOptions DefaultMargin = new("16mm", "16mm", "14mm", "14mm");

    private readonly IReadOnlyCollection<CommercialOfferTemplateDescriptor> _templates =
    [
        Create("classic", "Классическое КП", "Строгий макет с общей информацией и итоговой стоимостью."),
        Create("detailed", "Подробное КП", "Расширенный макет с характеристиками заказа и продуктов."),
        Create("estimate", "Смета", "Табличный макет для акцента на составе и стоимости.")
    ];

    public IReadOnlyCollection<CommercialOfferTemplateDescriptor> GetAll()
    {
        return _templates;
    }

    public CommercialOfferTemplateDescriptor GetById(string templateId)
    {
        var normalizedTemplateId = string.IsNullOrWhiteSpace(templateId)
            ? "classic"
            : templateId.Trim();

        return _templates.FirstOrDefault(template =>
                   string.Equals(template.Id, normalizedTemplateId, StringComparison.OrdinalIgnoreCase))
               ?? throw new InvalidOperationException($"Commercial offer template '{templateId}' was not found.");
    }

    private static CommercialOfferTemplateDescriptor Create(
        string id,
        string name,
        string description)
    {
        return new CommercialOfferTemplateDescriptor(
            id,
            name,
            description,
            Path.Combine("Reports", "CommercialOffers", "Templates", id, "template.scriban.html"),
            new PdfRenderOptions(Margin: DefaultMargin));
    }
}
