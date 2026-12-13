using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders;

public class OrderTemplateTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<OrderTemplate>();
    }

    [Fact]
    public void DefaultNameSearchPrefix_ReturnsDefaultTemplateName()
    {
        Assert.Equal("Новый шаблон заказа", OrderTemplate.DefaultNameSearchPrefix);
    }

    [Fact]
    public void CreateDefault_UsesGeneratedUniqueNameAndDefaultWorkflow()
    {
        var template = OrderTemplate.CreateDefault(
            TestIds.CompanyId,
            ["Новый шаблон заказа"],
            TestIds.MembershipId);

        Assert.Equal("Новый шаблон заказа 1", template.Name);
        AssertDefaultWorkflow(template);
    }

    [Fact]
    public void Create_CreatesTemplateWithDefaultWorkflow()
    {
        var template = OrderTemplate.Create(
            TestIds.CompanyId,
            "Order",
            TestIds.MembershipId);

        Assert.NotEqual(Guid.Empty, template.Id);
        Assert.Equal(TestIds.CompanyId, template.CompanyId);
        Assert.Equal("Order", template.Name);
        Assert.Equal(TestIds.MembershipId, template.AuditInfo.CreatedBy);
        AssertDefaultWorkflow(template);
    }

    [Fact]
    public void Restore_WithFormsAndStatuses_RestoresAndOrdersForms()
    {
        var id = Guid.NewGuid();
        var firstForm = OrderForm.Create(id, "Second", order: 1);
        var secondForm = OrderForm.Create(id, "First", order: 0);
        var status = OrderStatus.Create(id, TestIds.CompanyId, "Custom", OrderStatusColors.Blue);
        var auditInfo = AuditInfo.Create(TestIds.MembershipId);

        var template = OrderTemplate.Restore(
            id,
            TestIds.CompanyId,
            "Order",
            "Description",
            version: 3,
            isDefault: true,
            auditInfo,
            [firstForm, secondForm],
            [status]);

        Assert.Equal(id, template.Id);
        Assert.Equal(TestIds.CompanyId, template.CompanyId);
        Assert.Equal("Order", template.Name);
        Assert.Equal("Description", template.Description);
        Assert.Equal(3, template.Version);
        Assert.True(template.IsDefault);
        Assert.Same(auditInfo, template.AuditInfo);
        Assert.Equal([secondForm, firstForm], template.Forms);
        Assert.Equal([status], template.Statuses);
    }

    [Fact]
    public void Restore_WithNullFormsAndStatuses_RestoresEmptyCollections()
    {
        var template = OrderTemplate.Restore(
            Guid.NewGuid(),
            TestIds.CompanyId,
            "Order",
            description: null,
            version: 1,
            isDefault: false,
            AuditInfo.Create(TestIds.MembershipId));

        Assert.Empty(template.Forms);
        Assert.Empty(template.Statuses);
    }

    [Fact]
    public void Copy_CopiesFormsAndCreatesDefaultWorkflow()
    {
        var template = DomainTestData.OrderTemplate();
        template.ChangeDescription("Description", TestIds.MembershipId);
        var form = template.AddForm("Form", order: 1);
        var field = form.AddField(
            "customer",
            "Customer",
            description: null,
            isRequired: false,
            config: new TextFieldConfig());

        var copy = template.Copy(["Order (копия)"], TestIds.MembershipId);

        Assert.NotEqual(template.Id, copy.Id);
        Assert.Equal(TestIds.CompanyId, copy.CompanyId);
        Assert.Equal("Order (копия) 2", copy.Name);
        Assert.Equal("Description", copy.Description);
        Assert.Equal(1, copy.Version);
        Assert.False(copy.IsDefault);
        AssertDefaultWorkflow(copy);

        var copiedForm = Assert.Single(copy.Forms);
        Assert.NotEqual(form.Id, copiedForm.Id);
        Assert.Equal(copy.Id, copiedForm.OrderTemplateId);
        Assert.Equal(form.Name, copiedForm.Name);
        Assert.Equal(form.Order, copiedForm.Order);

        var copiedField = Assert.Single(copiedForm.Fields);
        Assert.NotEqual(field.Id, copiedField.Id);
        Assert.Equal(field.Key, copiedField.Key);
    }

    [Fact]
    public void CopyNameSearchPrefix_ReturnsCloneNameSearchPrefix()
    {
        var template = DomainTestData.OrderTemplate(name: "Order (копия) 3");

        Assert.Equal("Order", template.CopyNameSearchPrefix);
    }

    [Fact]
    public void Rename_WithValidName_UpdatesNameAndAuditInfo()
    {
        var template = DomainTestData.OrderTemplate();
        var membershipId = Guid.NewGuid();

        template.Rename("New order", membershipId);

        Assert.Equal("New order", template.Name);
        Assert.Equal(membershipId, template.AuditInfo.UpdatedBy);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithBlankName_ThrowsInvalidOperationException(string? name)
    {
        var template = DomainTestData.OrderTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.Rename(name!, TestIds.MembershipId));

        Assert.Equal("Название пустое", ex.Message);
    }

    [Fact]
    public void ChangeDescription_UpdatesDescriptionAndAuditInfo()
    {
        var template = DomainTestData.OrderTemplate();
        var membershipId = Guid.NewGuid();

        template.ChangeDescription("Description", membershipId);

        Assert.Equal("Description", template.Description);
        Assert.Equal(membershipId, template.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void AddForm_AddsForm()
    {
        var template = DomainTestData.OrderTemplate();

        var form = template.AddForm("Form", order: 2);

        Assert.Equal(template.Id, form.OrderTemplateId);
        Assert.Equal("Form", form.Name);
        Assert.Equal(2, form.Order);
        Assert.Contains(form, template.Forms);
    }

    [Fact]
    public void AddForm_WithoutExplicitOrder_AppendsAfterLastForm()
    {
        var template = DomainTestData.OrderTemplate();
        template.AddForm("First", order: 0);
        template.AddForm("Second", order: 1);

        var form = template.AddForm("Third");

        Assert.Equal(2, form.Order);
    }

    [Fact]
    public void AddForm_WithDuplicateNameIgnoringCase_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        template.AddForm("Form");

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddForm(" form "));

        Assert.Equal("Форма 'form' уже существует", ex.Message);
    }

    [Fact]
    public void RenameForm_WithExistingForm_RenamesForm()
    {
        var template = DomainTestData.OrderTemplate();
        var form = template.AddForm("Form");

        var result = template.RenameForm(form.Id, " Updated ");

        Assert.Same(form, result);
        Assert.Equal("Updated", form.Name);
    }

    [Fact]
    public void RenameForm_WithDuplicateNameIgnoringCase_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        template.AddForm("First");
        var second = template.AddForm("Second");

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.RenameForm(second.Id, " first "));

        Assert.Equal("Форма 'first' уже существует", ex.Message);
    }

    [Fact]
    public void RemoveForm_WithExistingForm_RemovesFormAndReordersRemainingForms()
    {
        var template = DomainTestData.OrderTemplate();
        var first = template.AddForm("First");
        var second = template.AddForm("Second");
        var third = template.AddForm("Third");

        var removed = template.RemoveForm(second.Id);

        Assert.Same(second, removed);
        Assert.Equal([first, third], template.Forms.OrderBy(x => x.Order));
        Assert.Equal(0, first.Order);
        Assert.Equal(1, third.Order);
    }

    [Fact]
    public void AddDefaultFieldToForm_WithValidType_AddsField()
    {
        var template = DomainTestData.OrderTemplate();
        var form = template.AddForm("Form");

        var field = template.AddDefaultFieldToForm(form.Id, FieldType.Text);

        Assert.IsType<FieldDefinition>(field);
        Assert.Equal(0, field.Order);
        Assert.Contains(field, form.Fields);
        Assert.StartsWith("text_", field.Key);
        Assert.Equal("Текст", field.Name);
        Assert.Null(field.Description);
        Assert.False(field.IsRequired);
        Assert.IsType<TextFieldConfig>(field.Config);
    }

    [Fact]
    public void UpdateField_WithValidData_UpdatesFieldDefinition()
    {
        var template = DomainTestData.OrderTemplate();
        var form = template.AddForm("Form");
        var field = form.AddField(
            "customer",
            "Customer",
            description: null,
            isRequired: false,
            config: new TextFieldConfig());

        var updated = template.UpdateField(
            field.Id,
            "updated",
            "Updated",
            "Description",
            isRequired: true,
            config: new TextFieldConfig { MaxLength = 100 });

        Assert.Same(field, updated);
        Assert.Equal("updated", field.Key);
        Assert.Equal("Updated", field.Name);
        Assert.Equal("Description", field.Description);
        Assert.True(field.IsRequired);
        Assert.Equal(100, ((TextFieldConfig)field.Config).MaxLength);
    }

    [Fact]
    public void UpdateField_WithDuplicateKeyInTemplate_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        var firstForm = template.AddForm("First");
        var secondForm = template.AddForm("Second");
        firstForm.AddField(
            "customer",
            "Customer",
            description: null,
            isRequired: false,
            config: new TextFieldConfig());
        var field = secondForm.AddField(
            "contact",
            "Contact",
            description: null,
            isRequired: false,
            config: new TextFieldConfig());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.UpdateField(
                field.Id,
                "customer",
                "Customer",
                description: null,
                isRequired: false,
                config: new TextFieldConfig()));

        Assert.Equal("Field with key 'customer' already exists in template", ex.Message);
    }

    [Fact]
    public void RemoveField_WithExistingField_RemovesField()
    {
        var template = DomainTestData.OrderTemplate();
        var form = template.AddForm("Form");
        var field = form.AddField(
            "field",
            "Field",
            description: null,
            isRequired: false,
            config: new TextFieldConfig());

        var removed = template.RemoveField(field.Id);

        Assert.Same(field, removed);
        Assert.Empty(form.Fields);
    }

    [Fact]
    public void AddStatus_WithUniqueName_AddsStatus()
    {
        var template = DomainTestData.OrderTemplate();

        var status = template.AddStatus("Approved", OrderStatusColors.Green, isStarted: false, isFinal: true);

        Assert.Equal(template.Id, status.OrderTemplateId);
        Assert.Equal(TestIds.CompanyId, status.CompanyId);
        Assert.Equal("Approved", status.Name);
        Assert.Equal(OrderStatusColors.Green, status.Color);
        Assert.True(status.IsFinal);
        Assert.Contains(status, template.Statuses);
    }

    [Fact]
    public void AddStatus_WithDuplicateNameIgnoringCase_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        template.AddStatus("Approved", OrderStatusColors.Green);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddStatus("approved", OrderStatusColors.Green));

        Assert.Equal("Статус 'approved' уже существует", ex.Message);
    }

    [Fact]
    public void AddStatus_WithSecondStartedStatus_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddStatus(
                "New started",
                OrderStatusColors.Purple,
                isStarted: true));

        Assert.Equal("Стартовый статус уже существует", ex.Message);
    }

    [Fact]
    public void AddStatus_WithUnsupportedColor_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddStatus("Approved", "green"));

        Assert.Equal("Недопустимый цвет статуса 'green'", ex.Message);
    }

    [Fact]
    public void RemoveStatus_WithUnknownStatus_DoesNothing()
    {
        var template = DomainTestData.OrderTemplate();
        var count = template.Statuses.Count;

        template.RemoveStatus(Guid.NewGuid());

        Assert.Equal(count, template.Statuses.Count);
    }

    [Fact]
    public void RemoveStatus_WithStartedStatus_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        var draft = template.Statuses.Single(x => x.IsStarted);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.RemoveStatus(draft.Id));

        Assert.Equal("Нельзя удалить стартовый статус", ex.Message);
    }

    [Fact]
    public void RemoveStatus_WithNonStartedStatus_RemovesStatusAndTransitionsToIt()
    {
        var template = DomainTestData.OrderTemplate();
        var draft = template.Statuses.Single(x => x.IsStarted);
        var status = template.AddStatus("Approved", OrderStatusColors.Green);
        draft.AllowTransitionTo(status);

        template.RemoveStatus(status.Id);

        Assert.DoesNotContain(status, template.Statuses);
        Assert.False(draft.CanTransitionTo(status.Id));
    }

    [Fact]
    public void GetStatus_WithExistingStatus_ReturnsStatus()
    {
        var template = DomainTestData.OrderTemplate();
        var status = template.Statuses.First();

        var result = template.GetStatus(status.Id);

        Assert.Same(status, result);
    }

    [Fact]
    public void GetStatus_WithUnknownStatus_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.GetStatus(Guid.NewGuid()));

        Assert.Equal("Статус не найден", ex.Message);
    }

    [Fact]
    public void UpdateStatus_WithExistingStatus_UpdatesStatus()
    {
        var template = DomainTestData.OrderTemplate();
        var status = template.Statuses.First();

        var result = template.UpdateStatus(
            status.Id,
            "Updated",
            OrderStatusColors.Red,
            isStarted: false,
            isFinal: true);

        Assert.Same(status, result);
        Assert.Equal("Updated", status.Name);
        Assert.Equal(OrderStatusColors.Red, status.Color);
        Assert.False(status.IsStarted);
        Assert.True(status.IsFinal);
    }

    [Fact]
    public void UpdateStatus_WithDuplicateNameIgnoringCase_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        var status = template.AddStatus("Approved", OrderStatusColors.Green);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.UpdateStatus(
                status.Id,
                "черновик",
                OrderStatusColors.Red,
                isStarted: false,
                isFinal: false));

        Assert.Equal("Статус черновик уже существует", ex.Message);
    }

    [Fact]
    public void UpdateStatus_WithSecondStartedStatus_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        var status = template.AddStatus("Approved", OrderStatusColors.Green);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.UpdateStatus(
                status.Id,
                status.Name,
                status.Color,
                isStarted: true,
                isFinal: false));

        Assert.Equal("Стартовый статус уже существует", ex.Message);
    }

    [Fact]
    public void UpdateStatus_WithExistingStartedStatus_DoesNotThrow()
    {
        var template = DomainTestData.OrderTemplate();
        var status = template.Statuses.Single(x => x.IsStarted);

        template.UpdateStatus(
            status.Id,
            status.Name,
            status.Color,
            isStarted: true,
            isFinal: status.IsFinal);

        Assert.True(status.IsStarted);
    }

    [Fact]
    public void UpdateStatus_WithUnsupportedColor_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.OrderTemplate();
        var status = template.AddStatus("Approved", OrderStatusColors.Green);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.UpdateStatus(
                status.Id,
                "Approved",
                "red",
                isStarted: false,
                isFinal: false));

        Assert.Equal("Недопустимый цвет статуса 'red'", ex.Message);
    }

    private static void AssertDefaultWorkflow(OrderTemplate template)
    {
        Assert.Equal(2, template.Statuses.Count);

        var draft = template.Statuses.Single(x => x.IsStarted);
        var completed = template.Statuses.Single(x => x.IsFinal);

        Assert.Equal("Черновик", draft.Name);
        Assert.Equal(OrderStatus.DraftColor, draft.Color);
        Assert.Equal("Завершён", completed.Name);
        Assert.Equal(OrderStatus.CompletedColor, completed.Color);
        Assert.True(draft.CanTransitionTo(completed.Id));
    }
}
