using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Products;
using OrderTemplate = Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates.OrderTemplate;

namespace Core.CPQ.ProductConfigurator.Application.Builders;

public class OrderBuilder
{
    private OrderTemplate? _orderTemplate;
    private readonly Dictionary<string, object?> _orderValues = new();
    private readonly List<Guid> _products = [];
    private Guid _statusId;
    private Guid _companyId;
    private Guid _userId;
    private int _number;

    public OrderBuilder WithTemplate(OrderTemplate orderTemplate)
    {
        _orderTemplate = orderTemplate;
        return this;
    }

    public OrderBuilder WithValue(string fieldKey, object? value)
    {
        _orderValues[fieldKey] = value;
        return this;
    }

    public OrderBuilder WithCompanyId(Guid companyId)
    {
        _companyId = companyId;
        return this;
    }

    public OrderBuilder WithUserId(Guid membershipId)
    {
        _userId = membershipId;
        return this;
    }

    public OrderBuilder WithNumber(int number)
    {
        _number = number;
        return this;
    }

    public OrderBuilder WithStatusId(Guid statusId)
    {
        _statusId = statusId;
        return this;
    }

    public OrderBuilder AddProduct(Product product)
    {
        _products.Add(product.Id); 
        return this;
    }

    public Order Build()
    {
        if (_orderTemplate is null)
            throw new ArgumentNullException(nameof(_orderTemplate));

        if (_statusId == Guid.Empty)
            throw new ArgumentException("StatusId is required");

        if (_companyId == Guid.Empty)
            throw new ArgumentException("CompanyId is required");

        if (_userId == Guid.Empty)
            throw new ArgumentException("MembershipId is required");

        if (_number <= 0)
            throw new ArgumentException("Order number is required");

        return Order.Create(
            _companyId,
            _number,
            _orderTemplate.Id,
            _statusId,
            _userId);
    }
}
