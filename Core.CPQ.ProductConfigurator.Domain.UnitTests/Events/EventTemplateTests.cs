using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Domain.Events.ValueObjects;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Events;

public class EventTemplateTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<EventTemplate>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesTemplate()
    {
        var template = EventTemplate.Create(
            TestIds.CompanyId,
            "  Installation  ",
            TestIds.MembershipId,
            "Description");

        Assert.NotEqual(Guid.Empty, template.Id);
        Assert.Equal(TestIds.CompanyId, template.CompanyId);
        Assert.Equal("Installation", template.Name);
        Assert.Equal("Description", template.Description);
        Assert.Equal(1, template.Version);
        Assert.False(template.IsDefault);
        Assert.Equal(TestIds.MembershipId, template.AuditInfo.CreatedBy);
        Assert.Empty(template.Fields);
        Assert.Empty(template.Statuses);
    }

    [Fact]
    public void Restore_WithFieldsAndStatuses_RestoresAndOrdersFields()
    {
        var id = Guid.NewGuid();
        var firstField = CreateTemplateField(id, key: "second", order: 1);
        var secondField = CreateTemplateField(id, key: "first", order: 0);
        var status = EventStatus.Create(id, TestIds.CompanyId, "Draft", "gray", isStarted: true);
        var auditInfo = AuditInfo.Create(TestIds.MembershipId);

        var template = EventTemplate.Restore(
            id,
            TestIds.CompanyId,
            "Template",
            "Description",
            version: 2,
            isDefault: true,
            auditInfo,
            [firstField, secondField],
            [status]);

        Assert.Equal(id, template.Id);
        Assert.Equal(TestIds.CompanyId, template.CompanyId);
        Assert.Equal("Template", template.Name);
        Assert.Equal("Description", template.Description);
        Assert.Equal(2, template.Version);
        Assert.True(template.IsDefault);
        Assert.Same(auditInfo, template.AuditInfo);
        Assert.Equal([secondField, firstField], template.Fields);
        Assert.Equal([status], template.Statuses);
    }

    [Fact]
    public void Restore_WithNullFieldsAndStatuses_RestoresEmptyCollections()
    {
        var template = EventTemplate.Restore(
            Guid.NewGuid(),
            TestIds.CompanyId,
            "Template",
            description: null,
            version: 1,
            isDefault: false,
            AuditInfo.Create(TestIds.MembershipId));

        Assert.Empty(template.Fields);
        Assert.Empty(template.Statuses);
    }

    [Theory]
    [MemberData(nameof(InvalidRestoreArguments))]
    public void Restore_WithInvalidArguments_ThrowsArgumentException(
        Guid id,
        Guid companyId,
        string name,
        int version,
        string expectedParamName)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            EventTemplate.Restore(
                id,
                companyId,
                name,
                description: null,
                version,
                isDefault: false,
                AuditInfo.Create(TestIds.MembershipId)));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    public static TheoryData<Guid, Guid, string, int, string> InvalidRestoreArguments()
    {
        return new TheoryData<Guid, Guid, string, int, string>
        {
            { Guid.Empty, TestIds.CompanyId, "Template", 1, "id" },
            { Guid.NewGuid(), Guid.Empty, "Template", 1, "companyId" },
            { Guid.NewGuid(), TestIds.CompanyId, "", 1, "name" },
            { Guid.NewGuid(), TestIds.CompanyId, "   ", 1, "name" },
            { Guid.NewGuid(), TestIds.CompanyId, "Template", 0, "version" },
            { Guid.NewGuid(), TestIds.CompanyId, "Template", -1, "version" }
        };
    }

    [Fact]
    public void Restore_WithNullAuditInfo_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            EventTemplate.Restore(
                Guid.NewGuid(),
                TestIds.CompanyId,
                "Template",
                description: null,
                version: 1,
                isDefault: false,
                auditInfo: null!));

        Assert.Equal("auditInfo", ex.ParamName);
    }

    [Fact]
    public void Restore_WithDuplicatedFieldIds_ThrowsInvalidOperationException()
    {
        var id = Guid.NewGuid();
        var fieldId = Guid.NewGuid();
        var fields = new[]
        {
            CreateTemplateField(id, fieldId, "width", 0),
            CreateTemplateField(id, fieldId, "height", 1)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            RestoreTemplate(id, fields: fields));

        Assert.Equal("Event template contains duplicated fields", ex.Message);
    }

    [Fact]
    public void Restore_WithDuplicatedFieldKeys_ThrowsInvalidOperationException()
    {
        var id = Guid.NewGuid();
        var fields = new[]
        {
            CreateTemplateField(id, key: "width", order: 0),
            CreateTemplateField(id, key: "WIDTH", order: 1)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            RestoreTemplate(id, fields: fields));

        Assert.Equal("Event template contains duplicated field keys", ex.Message);
    }

    [Fact]
    public void Restore_WithDuplicatedFieldOrders_ThrowsInvalidOperationException()
    {
        var id = Guid.NewGuid();
        var fields = new[]
        {
            CreateTemplateField(id, key: "width", order: 0),
            CreateTemplateField(id, key: "height", order: 0)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            RestoreTemplate(id, fields: fields));

        Assert.Equal("Event template contains duplicated field orders", ex.Message);
    }

    [Fact]
    public void Restore_WithMultipleStartedStatuses_ThrowsInvalidOperationException()
    {
        var id = Guid.NewGuid();
        var statuses = new[]
        {
            EventStatus.Create(id, TestIds.CompanyId, "Draft", "gray", isStarted: true),
            EventStatus.Create(id, TestIds.CompanyId, "New", "blue", isStarted: true)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            RestoreTemplate(id, statuses: statuses));

        Assert.Equal("Event template contains multiple started statuses", ex.Message);
    }

    [Fact]
    public void Restore_WithDuplicatedStatusNames_ThrowsInvalidOperationException()
    {
        var id = Guid.NewGuid();
        var statuses = new[]
        {
            EventStatus.Create(id, TestIds.CompanyId, "Draft", "gray"),
            EventStatus.Create(id, TestIds.CompanyId, " draft ", "blue")
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            RestoreTemplate(id, statuses: statuses));

        Assert.Equal("Event template contains duplicated status names", ex.Message);
    }

    [Fact]
    public void Rename_WithValidName_UpdatesNameAndAuditInfo()
    {
        var template = CreateTemplate();
        var membershipId = Guid.NewGuid();

        template.Rename("  Updated  ", membershipId);

        Assert.Equal("Updated", template.Name);
        Assert.Equal(membershipId, template.AuditInfo.UpdatedBy);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithBlankName_ThrowsInvalidOperationException(string? name)
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.Rename(name!, TestIds.MembershipId));

        Assert.Equal("Название шаблона события пустое", ex.Message);
    }

    [Fact]
    public void ChangeDescription_UpdatesDescriptionAndAuditInfo()
    {
        var template = CreateTemplate();
        var membershipId = Guid.NewGuid();

        template.ChangeDescription("Updated", membershipId);

        Assert.Equal("Updated", template.Description);
        Assert.Equal(membershipId, template.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void AddField_AddsFieldAtNextOrder()
    {
        var template = CreateTemplate();

        var templateField = template.AddField(
            "width",
            "Width",
            description: null,
            isRequired: true,
            config: new TextFieldConfig(),
            DomainTestData.FieldSchemaValidator());

        Assert.Contains(templateField, template.Fields);
        Assert.Equal("width", templateField.Key);
        Assert.Equal("Width", templateField.Name);
        Assert.Equal(0, templateField.Order);
        Assert.True(templateField.IsRequired);
    }

    [Fact]
    public void AddField_WithNullConfig_ThrowsArgumentNullException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<ArgumentNullException>(() =>
            template.AddField(
                "width",
                "Width",
                description: null,
                isRequired: false,
                config: null!,
                DomainTestData.FieldSchemaValidator()));

        Assert.Equal("config", ex.ParamName);
    }

    [Fact]
    public void AddField_WithDuplicateKey_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        template.AddField("width", "Width", description: null, isRequired: false, config: new TextFieldConfig(), DomainTestData.FieldSchemaValidator());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddField("WIDTH", "Width duplicate", description: null, isRequired: false, config: new TextFieldConfig(), DomainTestData.FieldSchemaValidator()));

        Assert.Equal("Field with key 'WIDTH' already exists in event template", ex.Message);
    }

    [Fact]
    public void AddField_WithInvalidSchema_DoesNotChangeFields()
    {
        var template = CreateTemplate();

        Assert.Throws<ValidationException>(() =>
            template.AddField(
                "width",
                "Width",
                description: null,
                isRequired: false,
                config: new TextFieldConfig { MinLength = 10, MaxLength = 5 },
                DomainTestData.FieldSchemaValidator()));

        Assert.Empty(template.Fields);
    }

    [Fact]
    public void RemoveField_RemovesFieldAndReordersRemainingFields()
    {
        var template = CreateTemplate();
        var width = template.AddField("width", "Width", description: null, isRequired: false, config: new TextFieldConfig(), DomainTestData.FieldSchemaValidator());
        var height = template.AddField("height", "Height", description: null, isRequired: false, config: new TextFieldConfig(), DomainTestData.FieldSchemaValidator());

        template.RemoveField(width.Id);

        var remainingField = Assert.Single(template.Fields);
        Assert.Equal(height.Id, remainingField.Id);
        Assert.Equal(0, remainingField.Order);
    }

    [Fact]
    public void RemoveField_WithUnknownField_ThrowsValidationException()
    {
        var template = CreateTemplate();
        var fieldId = Guid.NewGuid();

        var ex = Assert.Throws<ValidationException>(() =>
            template.RemoveField(fieldId));

        Assert.Equal($"Field '{fieldId}' not found in event template", ex.Message);
    }

    [Fact]
    public void UpdateField_UpdatesTemplateField()
    {
        var template = CreateTemplate();
        var templateField = template.AddField("width", "Width", description: null, isRequired: false, config: new TextFieldConfig(), DomainTestData.FieldSchemaValidator());

        template.UpdateField(
            templateField.Id,
            "customer",
            "Customer",
            "Customer description",
            isRequired: true,
            config: new TextFieldConfig { DefaultValue = "Default" },
            DomainTestData.FieldSchemaValidator());

        Assert.Equal("customer", templateField.Key);
        Assert.Equal("Customer", templateField.Name);
        Assert.Equal("Customer description", templateField.Description);
        Assert.True(templateField.IsRequired);
    }

    [Fact]
    public void UpdateField_WithInvalidSchema_DoesNotChangeField()
    {
        var template = CreateTemplate();
        var originalConfig = new TextFieldConfig { MinLength = 1, MaxLength = 10 };
        var templateField = template.AddField(
            "width",
            "Width",
            description: null,
            isRequired: false,
            originalConfig,
            DomainTestData.FieldSchemaValidator());

        Assert.Throws<ValidationException>(() =>
            template.UpdateField(
                templateField.Id,
                "updated-width",
                "Updated width",
                description: "Updated description",
                isRequired: true,
                config: new TextFieldConfig { MinLength = 10, MaxLength = 5 },
                DomainTestData.FieldSchemaValidator()));

        Assert.Equal("width", templateField.Key);
        Assert.Equal("Width", templateField.Name);
        Assert.Null(templateField.Description);
        Assert.False(templateField.IsRequired);
        Assert.Same(originalConfig, templateField.Config);
    }

    [Fact]
    public void AddStatus_AddsStatus()
    {
        var template = CreateTemplate();

        var status = template.AddStatus("Draft", "gray", isStarted: true);

        Assert.Contains(status, template.Statuses);
        Assert.Equal(template.Id, status.EventTemplateId);
        Assert.Equal(template.CompanyId, status.CompanyId);
        Assert.True(status.IsStarted);
    }

    [Fact]
    public void AddStatus_WithDuplicateName_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        template.AddStatus("Draft", "gray");

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddStatus("DRAFT", "blue"));

        Assert.Equal("Статус 'DRAFT' уже существует", ex.Message);
    }

    [Fact]
    public void AddStatus_WithSecondStartedStatus_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        template.AddStatus("Draft", "gray", isStarted: true);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddStatus("New", "blue", isStarted: true));

        Assert.Equal("Стартовый статус уже существует", ex.Message);
    }

    [Fact]
    public void ConfigureWorkflow_WithDefinitions_AddsStatusesAndTransitions()
    {
        var template = CreateTemplate();

        template.ConfigureWorkflow([
            new EventWorkflowStatusDefinition(
                "Draft",
                "gray",
                isStarted: true,
                isFinal: false,
                ["Done"]),
            new EventWorkflowStatusDefinition(
                "Done",
                "green",
                isStarted: false,
                isFinal: true,
                [])
        ]);

        var draft = Assert.Single(template.Statuses, x => x.Name == "Draft");
        var done = Assert.Single(template.Statuses, x => x.Name == "Done");
        Assert.True(draft.CanTransitionTo(done.Id));
    }

    [Fact]
    public void ConfigureWorkflow_WithUnknownTransition_ThrowsValidationException()
    {
        var template = CreateTemplate();

        var exception = Assert.Throws<ValidationException>(() =>
            template.ConfigureWorkflow([
                new EventWorkflowStatusDefinition(
                    "Draft",
                    "gray",
                    isStarted: true,
                    isFinal: false,
                    ["Missing"])
            ]));

        Assert.Equal(
            "Статус перехода 'Missing' не найден в шаблоне события",
            exception.Message);
        Assert.Empty(template.Statuses);
    }

    [Fact]
    public void ConfigureWorkflow_WithoutDefinitions_AddsDefaultWorkflow()
    {
        var template = CreateTemplate();

        template.ConfigureWorkflow([]);

        Assert.Equal(2, template.Statuses.Count);
        Assert.Single(template.Statuses, x => x.IsStarted);
        Assert.Single(template.Statuses, x => x.IsFinal);
    }

    [Fact]
    public void GetStartedStatus_ReturnsStartedStatus()
    {
        var template = CreateTemplate();
        var draft = template.AddStatus("Draft", "gray", isStarted: true);
        template.AddStatus("Done", "green", isFinal: true);

        var started = template.GetStartedStatus();

        Assert.Equal(draft.Id, started.Id);
    }

    [Fact]
    public void GetField_WithExistingField_ReturnsField()
    {
        var templateId = Guid.NewGuid();
        var field = FieldDefinition.Create(
            "customer",
            "Customer",
            description: null,
            isRequired: false,
            config: new TextFieldConfig(),
            order: 0);
        var template = RestoreTemplate(templateId, fields: [field]);

        var result = template.GetField(field.Id);

        Assert.Same(field, result);
    }

    [Fact]
    public void GetField_WithUnknownField_ThrowsValidationException()
    {
        var template = CreateTemplate();
        var fieldId = Guid.NewGuid();

        var ex = Assert.Throws<ValidationException>(() =>
            template.GetField(fieldId));

        Assert.Equal($"Field '{fieldId}' not found in event template", ex.Message);
    }

    [Fact]
    public void EnsureNoUnknownFields_WithKnownKeys_DoesNotThrow()
    {
        var templateId = Guid.NewGuid();
        var fields = new[]
        {
            CreateTemplateField(templateId, key: "customer", order: 0),
            CreateTemplateField(templateId, key: "comment", order: 1)
        };
        var template = RestoreTemplate(templateId, fields: fields);

        template.EnsureNoUnknownFields(["CUSTOMER", "comment"]);
    }

    [Fact]
    public void EnsureNoUnknownFields_WithUnknownKeys_ThrowsValidationException()
    {
        var templateId = Guid.NewGuid();
        var fields = new[]
        {
            CreateTemplateField(templateId, key: "customer", order: 0)
        };
        var template = RestoreTemplate(templateId, fields: fields);

        var ex = Assert.Throws<ValidationException>(() =>
            template.EnsureNoUnknownFields(["customer", "unknown"]));

        Assert.Equal("Поля не найдены в шаблоне события: unknown", ex.Message);
    }

    [Fact]
    public void DeleteStatus_WithStartedStatus_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        var draft = template.AddStatus("Draft", "gray", isStarted: true);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.DeleteStatus(draft.Id));

        Assert.Equal("Нельзя удалить стартовый статус", ex.Message);
    }

    [Fact]
    public void DeleteStatus_WithUnknownStatus_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.DeleteStatus(Guid.NewGuid()));

        Assert.Equal("Статус не найден", ex.Message);
    }

    [Fact]
    public void DeleteStatus_RemovesStatusAndTransitionsToIt()
    {
        var template = CreateTemplate();
        var draft = template.AddStatus("Draft", "gray", isStarted: true);
        var review = template.AddStatus("Review", "blue");
        var done = template.AddStatus("Done", "green", isFinal: true);
        template.AddTransition(draft.Id, review.Id);
        template.AddTransition(review.Id, done.Id);

        template.DeleteStatus(review.Id);

        Assert.DoesNotContain(template.Statuses, x => x.Id == review.Id);
        Assert.False(draft.CanTransitionTo(review.Id));
        Assert.DoesNotContain(review.Id, draft.AllowedTransitionIds);
    }

    [Fact]
    public void AddTransition_AddsTransitionBetweenTemplateStatuses()
    {
        var template = CreateTemplate();
        var draft = template.AddStatus("Draft", "gray", isStarted: true);
        var done = template.AddStatus("Done", "green", isFinal: true);

        template.AddTransition(draft.Id, done.Id);
        template.AddTransition(draft.Id, done.Id);

        Assert.Equal([done.Id], draft.AllowedTransitionIds);
    }

    [Fact]
    public void AddTransition_ToUnknownStatus_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        var draft = template.AddStatus("Draft", "gray", isStarted: true);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.AddTransition(draft.Id, Guid.NewGuid()));

        Assert.Equal("Статус не найден", ex.Message);
    }

    [Fact]
    public void RemoveTransition_RemovesTransition()
    {
        var template = CreateTemplate();
        var draft = template.AddStatus("Draft", "gray", isStarted: true);
        var done = template.AddStatus("Done", "green", isFinal: true);
        template.AddTransition(draft.Id, done.Id);

        template.RemoveTransition(draft.Id, done.Id);

        Assert.False(draft.CanTransitionTo(done.Id));
    }

    [Fact]
    public void AddDefaultWorkflow_WhenStatusesEmpty_AddsDraftAndCompletedWithTransition()
    {
        var template = CreateTemplate();

        template.AddDefaultWorkflow();

        Assert.Equal(2, template.Statuses.Count);
        var draft = Assert.Single(template.Statuses, x => x.IsStarted);
        var completed = Assert.Single(template.Statuses, x => x.IsFinal);
        Assert.Equal("Черновик", draft.Name);
        Assert.Equal("Завершён", completed.Name);
        Assert.True(draft.CanTransitionTo(completed.Id));
    }

    [Fact]
    public void AddDefaultWorkflow_WhenStatusesExist_DoesNothing()
    {
        var template = CreateTemplate();
        var status = template.AddStatus("Custom", "blue");

        template.AddDefaultWorkflow();

        Assert.Equal([status], template.Statuses);
    }

    private static EventTemplate CreateTemplate()
    {
        return EventTemplate.Create(
            TestIds.CompanyId,
            "Template",
            TestIds.MembershipId);
    }

    private static EventTemplate RestoreTemplate(
        Guid id,
        IEnumerable<FieldDefinition>? fields = null,
        IEnumerable<EventStatus>? statuses = null)
    {
        return EventTemplate.Restore(
            id,
            TestIds.CompanyId,
            "Template",
            description: null,
            version: 1,
            isDefault: false,
            AuditInfo.Create(TestIds.MembershipId),
            fields,
            statuses);
    }

    private static FieldDefinition CreateTemplateField(
        Guid eventTemplateId,
        Guid? fieldId = null,
        string key = "field",
        int order = 0)
    {
        return FieldDefinition.Restore(
            fieldId ?? Guid.NewGuid(),
            key,
            "Field",
            description: null,
            isRequired: false,
            config: new TextFieldConfig(),
            order);
    }
}
