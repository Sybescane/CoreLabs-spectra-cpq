using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders;

public class OrderTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<Order>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesOrderWithPriorityVariant()
    {
        var order = Order.Create(
            TestIds.CompanyId,
            number: 10,
            TestIds.OrderTemplateId,
            TestIds.OrderStatusId,
            TestIds.MembershipId);

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(TestIds.CompanyId, order.CompanyId);
        Assert.Equal(10, order.Number);
        Assert.Equal(TestIds.OrderTemplateId, order.TemplateId);
        Assert.Equal(TestIds.OrderStatusId, order.CurrentStatusId);
        Assert.Equal(TestIds.MembershipId, order.AuditInfo.CreatedBy);
        Assert.Null(order.CurrentStatus);

        var variant = Assert.Single(order.Variants);
        Assert.Equal(TestIds.CompanyId, variant.CompanyId);
        Assert.Equal(order.Id, variant.OrderId);
        Assert.True(variant.IsPriority);
    }

    [Theory]
    [MemberData(nameof(InvalidCreateArguments))]
    public void Create_WithInvalidArguments_ThrowsArgumentException(
        Guid companyId,
        int number,
        Guid templateId,
        Guid currentStatusId,
        string expectedParamName)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Order.Create(
                companyId,
                number,
                templateId,
                currentStatusId,
                TestIds.MembershipId));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    public static TheoryData<Guid, int, Guid, Guid, string> InvalidCreateArguments()
    {
        return new TheoryData<Guid, int, Guid, Guid, string>
        {
            { Guid.Empty, 1, TestIds.OrderTemplateId, TestIds.OrderStatusId, "companyId" },
            { TestIds.CompanyId, 0, TestIds.OrderTemplateId, TestIds.OrderStatusId, "number" },
            { TestIds.CompanyId, -1, TestIds.OrderTemplateId, TestIds.OrderStatusId, "number" },
            { TestIds.CompanyId, 1, Guid.Empty, TestIds.OrderStatusId, "templateId" },
            { TestIds.CompanyId, 1, TestIds.OrderTemplateId, Guid.Empty, "currentStatusId" }
        };
    }

    [Fact]
    public void Restore_WithStatusAndVariants_RestoresOrder()
    {
        var id = Guid.NewGuid();
        var auditInfo = DomainTestData.AuditInfo();
        var currentStatus = OrderStatus.Create(
            TestIds.OrderTemplateId,
            TestIds.CompanyId,
            "Draft",
            OrderStatusColors.Gray,
            isStarted: true);
        var firstVariant = DomainTestData.OrderVariant(orderId: id, isPriority: true);
        var secondVariant = DomainTestData.OrderVariant(orderId: id, isPriority: false);

        var order = Order.Restore(
            id,
            TestIds.CompanyId,
            number: 15,
            TestIds.OrderTemplateId,
            currentStatus.Id,
            auditInfo,
            currentStatus,
            [firstVariant, secondVariant]);

        Assert.Equal(id, order.Id);
        Assert.Equal(TestIds.CompanyId, order.CompanyId);
        Assert.Equal(15, order.Number);
        Assert.Equal(TestIds.OrderTemplateId, order.TemplateId);
        Assert.Equal(currentStatus.Id, order.CurrentStatusId);
        Assert.Same(currentStatus, order.CurrentStatus);
        Assert.Same(auditInfo, order.AuditInfo);
        Assert.Equal([firstVariant, secondVariant], order.Variants);
    }

    [Fact]
    public void Restore_WithNullVariants_RestoresEmptyVariants()
    {
        var order = Order.Restore(
            Guid.NewGuid(),
            TestIds.CompanyId,
            number: 1,
            TestIds.OrderTemplateId,
            TestIds.OrderStatusId,
            DomainTestData.AuditInfo());

        Assert.Empty(order.Variants);
        Assert.Null(order.CurrentStatus);
    }

    [Fact]
    public void AddVariant_AddsVariantForOrder()
    {
        var order = CreateOrder();

        var variant = order.AddVariant(isPriority: false);

        Assert.Contains(variant, order.Variants);
        Assert.Equal(order.CompanyId, variant.CompanyId);
        Assert.Equal(order.Id, variant.OrderId);
        Assert.False(variant.IsPriority);
    }

    [Fact]
    public void ChangeStatus_WithAllowedTransition_UpdatesStatusAndAuditInfo()
    {
        var currentStatus = OrderStatus.Create(
            TestIds.OrderTemplateId,
            TestIds.CompanyId,
            "Draft",
            OrderStatusColors.Gray,
            isStarted: true);
        var targetStatus = OrderStatus.Create(
            TestIds.OrderTemplateId,
            TestIds.CompanyId,
            "Approved",
            OrderStatusColors.Green);
        currentStatus.AllowTransitionTo(targetStatus);
        var order = CreateOrder(currentStatusId: currentStatus.Id, currentStatus: currentStatus);
        var membershipId = Guid.NewGuid();

        order.ChangeStatus(currentStatus, targetStatus, membershipId);

        Assert.Equal(targetStatus.Id, order.CurrentStatusId);
        Assert.Same(targetStatus, order.CurrentStatus);
        Assert.Equal(membershipId, order.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void ChangeStatus_WithMismatchedCurrentStatus_ThrowsInvalidOperationException()
    {
        var currentStatus = OrderStatus.Create(
            TestIds.OrderTemplateId,
            TestIds.CompanyId,
            "Draft",
            OrderStatusColors.Gray);
        var targetStatus = OrderStatus.Create(
            TestIds.OrderTemplateId,
            TestIds.CompanyId,
            "Approved",
            OrderStatusColors.Green);
        var order = CreateOrder(currentStatusId: Guid.NewGuid());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            order.ChangeStatus(currentStatus, targetStatus, TestIds.MembershipId));

        Assert.Equal("Текущий статус заказа не совпадает", ex.Message);
    }

    [Fact]
    public void ChangeStatus_WithoutAllowedTransition_ThrowsInvalidOperationException()
    {
        var currentStatus = OrderStatus.Create(
            TestIds.OrderTemplateId,
            TestIds.CompanyId,
            "Draft",
            OrderStatusColors.Gray);
        var targetStatus = OrderStatus.Create(
            TestIds.OrderTemplateId,
            TestIds.CompanyId,
            "Approved",
            OrderStatusColors.Green);
        var order = CreateOrder(currentStatusId: currentStatus.Id, currentStatus: currentStatus);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            order.ChangeStatus(currentStatus, targetStatus, TestIds.MembershipId));

        Assert.Equal("Переход запрещён", ex.Message);
    }

    [Fact]
    public void SetStatus_WithValidStatusId_UpdatesStatusAndAuditInfo()
    {
        var order = CreateOrder();
        var statusId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();

        order.SetStatus(statusId, membershipId);

        Assert.Equal(statusId, order.CurrentStatusId);
        Assert.Equal(membershipId, order.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void SetStatus_WithEmptyStatusId_ThrowsArgumentException()
    {
        var order = CreateOrder();

        var ex = Assert.Throws<ArgumentException>(() =>
            order.SetStatus(Guid.Empty, TestIds.MembershipId));

        Assert.Equal("statusId", ex.ParamName);
    }

    private static Order CreateOrder(
        Guid? currentStatusId = null,
        OrderStatus? currentStatus = null)
    {
        return Order.Restore(
            Guid.NewGuid(),
            TestIds.CompanyId,
            number: 1,
            TestIds.OrderTemplateId,
            currentStatusId ?? TestIds.OrderStatusId,
            DomainTestData.AuditInfo(),
            currentStatus);
    }
}
