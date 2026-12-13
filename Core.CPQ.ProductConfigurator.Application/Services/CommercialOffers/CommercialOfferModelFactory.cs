using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Company.Contract.Queries;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;
using Core.CPQ.ProductConfigurator.Application.Services.Products;
using Core.CPQ.ProductConfigurator.Application.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Queries.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;

namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers;

internal sealed class CommercialOfferModelFactory(
    IProductService productService,
    IDispatcher dispatcher)
    : ICommercialOfferModelFactory
{
    public async Task<CommercialOfferDocumentModel> CreateAsync(
        CompanyContext companyContext,
        Guid orderId,
        CancellationToken ct = default)
    {
        var order = await dispatcher.Query(new GetOrderQuery(companyContext, orderId), ct);
        var orderTemplateResult = await dispatcher.Query(new GetOrderTemplateQuery(companyContext, order.TemplateId), ct);
        var orderTemplate = UnwrapOrderTemplate(orderTemplateResult);
        var products = await productService.GetProductsByOrderId(companyContext, orderId, ct);
        var company = await dispatcher.Query(new GetCompanyByIdQuery(companyContext.CompanyId), ct);

        var orderFieldLabels = BuildOrderFieldLabelMap(orderTemplate);
        var orderFieldValues = ExtractOrderFieldValues(order.OrderData);
        var orderFields = MapValuesToLabels(orderFieldValues, orderFieldLabels);

        var productBlocks = products
            .Select(MapProduct)
            .ToList();

        return new CommercialOfferDocumentModel
        {
            OfferNumber = order.Number.ToString(),
            CreatedAt = DateTime.UtcNow.ToString("dd.MM.yyyy"),
            Company = new CompanyBlock
            {
                Name = company.Name,
                Inn = company.Inn,
                Address = company.Address
            },
            Order = new OrderBlock
            {
                OrderId = order.Id,
                TemplateName = order.TemplateName,
                Status = order.Status.Name,
                Fields = orderFields
            },
            Products = productBlocks,
            TotalPrice = productBlocks.Sum(x => x.TotalPrice)
        };
    }

    private static ProductBlock MapProduct(OrderProductWithSchemaResponse product)
    {
        var labelMap = product.Template.Fields
            .ToDictionary(field => field.Id, field => field.Name);

        var values = ExtractProductFieldValues(product.Data);
        var fields = MapValuesToLabels(values, labelMap);

        return new ProductBlock
        {
            Name = product.Template.Name,
            Quantity = product.Quantity,
            UnitPrice = product.Price.UnitPrice ?? 0,
            TotalPrice = product.Price.TotalPrice ?? 0,
            Fields = fields
        };
    }

    private static OrderTemplateResponse UnwrapOrderTemplate(GetOrderTemplateResult result)
    {
        return result switch
        {
            OrderTemplateResponse template => template,
            OrderTemplateNotFoundError error => throw new NotFoundException(error.Message),
            OrderTemplateAccessForbiddenError error => throw new ForbiddenAccessException(error.Message),
            _ => throw new InvalidOperationException("Unexpected GetOrderTemplateResult case")
        };
    }

    private static Dictionary<Guid, string> BuildOrderFieldLabelMap(OrderTemplateResponse template)
    {
        return template.Forms
            .SelectMany(form => form.Fields)
            .ToDictionary(field => field.Id, field => field.Name);
    }

    private static Dictionary<Guid, string> ExtractOrderFieldValues(List<OrderFormDataResponse> forms)
    {
        var result = new Dictionary<Guid, string>();

        foreach (var form in forms)
        {
            foreach (var field in form.Fields)
            {
                AddValue(result, field.FieldId, field.Value);
            }
        }

        return result;
    }

    private static Dictionary<Guid, string> ExtractProductFieldValues(List<FieldDataResponse> fields)
    {
        var result = new Dictionary<Guid, string>();

        foreach (var field in fields)
        {
            AddValue(result, field.FieldId, field.Value);
        }

        return result;
    }

    private static void AddValue(
        IDictionary<Guid, string> result,
        Guid fieldId,
        object? rawValue)
    {
        if (rawValue is null)
        {
            return;
        }

        var value = ConvertValue(rawValue);

        if (!string.IsNullOrWhiteSpace(value))
        {
            result[fieldId] = value;
        }
    }

    private static List<KeyValuePair<string, string>> MapValuesToLabels(
        Dictionary<Guid, string> values,
        Dictionary<Guid, string> labelMap)
    {
        var result = new List<KeyValuePair<string, string>>();

        foreach (var (fieldId, value) in values)
        {
            if (labelMap.TryGetValue(fieldId, out var label))
            {
                result.Add(new KeyValuePair<string, string>(label, value));
            }
        }

        return result;
    }

    private static string ConvertValue(object value)
    {
        return value switch
        {
            string text when IsIsoDateFormat(text, out var formattedDate) => formattedDate,
            string text => text,
            DateTime dateTime => dateTime.ToString("dd.MM.yyyy HH:mm"),
            bool boolean => boolean ? "Да" : "Нет",
            int or long or float or double or decimal => Convert.ToString(value) ?? string.Empty,
            _ => value.ToString() ?? string.Empty
        };
    }

    private static bool IsIsoDateFormat(
        string input,
        out string formattedDate)
    {
        formattedDate = string.Empty;

        if (string.IsNullOrWhiteSpace(input) || !input.Contains('T'))
        {
            return false;
        }

        if (!DateTime.TryParse(input, out var date))
        {
            return false;
        }

        formattedDate = date.ToString("dd.MM.yyyy HH:mm");
        return true;
    }
}
