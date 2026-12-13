using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Events;

public class EventTests
{
    private static readonly Guid EventTemplateId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private static readonly Guid EventStatusId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<Event>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesEventFromTemplate()
    {
        var template = CreateTemplate();
        var startedAt = new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc);
        var endsAt = startedAt.AddMinutes(150);

        var createdEvent = Event.Create(
            TestIds.CompanyId,
            template,
            EventStatusId,
            startedAt,
            endsAt,
            "  {\"width\":10}  ",
            TestIds.MembershipId);

        Assert.NotEqual(Guid.Empty, createdEvent.Id);
        Assert.Equal(TestIds.CompanyId, createdEvent.CompanyId);
        Assert.Equal(template.Id, createdEvent.TemplateId);
        Assert.Equal(EventStatusId, createdEvent.CurrentStatusId);
        Assert.Null(createdEvent.CurrentStatus);
        Assert.Equal(template.Name, createdEvent.EventName);
        Assert.Equal(startedAt, createdEvent.StartedAt);
        Assert.Equal(endsAt, createdEvent.EndsAt);
        Assert.Equal("  {\"width\":10}  ", createdEvent.DataJson);
        Assert.Equal(FieldValueOwnerType.Event, createdEvent.FieldValueOwnerType);
        Assert.Equal(TestIds.MembershipId, createdEvent.AuditInfo.CreatedBy);
    }

    [Fact]
    public void Create_WithBlankDataJson_UsesEmptyObject()
    {
        var createdEvent = Event.Create(
            TestIds.CompanyId,
            CreateTemplate(),
            EventStatusId,
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            "   ",
            TestIds.MembershipId);

        Assert.Equal("{}", createdEvent.DataJson);
    }

    [Fact]
    public void Create_WithNullTemplate_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            Event.Create(
                TestIds.CompanyId,
                template: null!,
                EventStatusId,
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                "{}",
                TestIds.MembershipId));

        Assert.Equal("template", ex.ParamName);
    }

    [Fact]
    public void Create_WithTemplateFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var template = EventTemplate.Create(
            TestIds.AnotherCompanyId,
            "Template",
            TestIds.MembershipId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            Event.Create(
                TestIds.CompanyId,
                template,
                EventStatusId,
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                "{}",
                TestIds.MembershipId));

        Assert.Equal("Event template belongs to another company", ex.Message);
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Create_WithNonUtcStartTime_ThrowsDomainException(DateTimeKind kind)
    {
        var startedAt = new DateTime(2026, 1, 2, 9, 0, 0, kind);
        var endsAt = new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc);

        var exception = Assert.Throws<DomainException>(() =>
            Event.Create(
                TestIds.CompanyId,
                CreateTemplate(),
                EventStatusId,
                startedAt,
                endsAt,
                "{}",
                TestIds.MembershipId));

        Assert.Equal("Event start time must be UTC.", exception.Message);
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Create_WithNonUtcEndTime_ThrowsDomainException(DateTimeKind kind)
    {
        var startedAt = new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc);
        var endsAt = new DateTime(2026, 1, 2, 10, 0, 0, kind);

        var exception = Assert.Throws<DomainException>(() =>
            Event.Create(
                TestIds.CompanyId,
                CreateTemplate(),
                EventStatusId,
                startedAt,
                endsAt,
                "{}",
                TestIds.MembershipId));

        Assert.Equal("Event end time must be UTC.", exception.Message);
    }

    [Fact]
    public void Restore_WithStatus_RestoresEvent()
    {
        var id = Guid.NewGuid();
        var status = EventStatus.Restore(
            EventStatusId,
            EventTemplateId,
            TestIds.CompanyId,
            "Draft",
            "gray",
            isStarted: true,
            isFinal: false);
        var startedAt = new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc);
        var auditInfo = AuditInfo.Create(TestIds.MembershipId);
        var executorId = Guid.NewGuid();

        var restoredEvent = Event.Restore(
            id,
            TestIds.CompanyId,
            EventTemplateId,
            EventStatusId,
            "Installation",
            startedAt,
            startedAt.AddMinutes(75),
            "{\"height\":2}",
            auditInfo,
            status,
            executorId);

        Assert.Equal(id, restoredEvent.Id);
        Assert.Equal(TestIds.CompanyId, restoredEvent.CompanyId);
        Assert.Equal(EventTemplateId, restoredEvent.TemplateId);
        Assert.Equal(EventStatusId, restoredEvent.CurrentStatusId);
        Assert.Same(status, restoredEvent.CurrentStatus);
        Assert.Equal("Installation", restoredEvent.EventName);
        Assert.Equal(startedAt, restoredEvent.StartedAt);
        Assert.Equal(startedAt.AddMinutes(75), restoredEvent.EndsAt);
        Assert.Equal(executorId, restoredEvent.ExecutorId);
        Assert.Equal("{\"height\":2}", restoredEvent.DataJson);
        Assert.Same(auditInfo, restoredEvent.AuditInfo);
    }

    [Theory]
    [MemberData(nameof(InvalidRestoreArguments))]
    public void Restore_WithInvalidArguments_ThrowsArgumentException(
        Guid companyId,
        Guid templateId,
        Guid currentStatusId,
        string eventName,
        DateTime endsAt,
        string expectedParamName)
    {
        var startedAt = new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc);
        var ex = Assert.Throws<ArgumentException>(() =>
            Event.Restore(
                Guid.NewGuid(),
                companyId,
                templateId,
                currentStatusId,
                eventName,
                startedAt,
                endsAt,
                "{}",
                AuditInfo.Create(TestIds.MembershipId)));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    public static TheoryData<Guid, Guid, Guid, string, DateTime, string> InvalidRestoreArguments()
    {
        var endsAt = new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc);
        return new TheoryData<Guid, Guid, Guid, string, DateTime, string>
        {
            { Guid.Empty, EventTemplateId, EventStatusId, "Event", endsAt, "companyId" },
            { TestIds.CompanyId, Guid.Empty, EventStatusId, "Event", endsAt, "templateId" },
            { TestIds.CompanyId, EventTemplateId, Guid.Empty, "Event", endsAt, "currentStatusId" },
            { TestIds.CompanyId, EventTemplateId, EventStatusId, "", endsAt, "eventName" },
            { TestIds.CompanyId, EventTemplateId, EventStatusId, "   ", endsAt, "eventName" }
        };
    }

    [Theory]
    [InlineData(9)]
    [InlineData(8)]
    public void Restore_WithEndNotAfterStart_ThrowsDomainException(int endHour)
    {
        var startedAt = new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc);

        var ex = Assert.Throws<DomainException>(() =>
            Event.Restore(
                Guid.NewGuid(),
                TestIds.CompanyId,
                EventTemplateId,
                EventStatusId,
                "Event",
                startedAt,
                new DateTime(2026, 1, 2, endHour, 0, 0, DateTimeKind.Utc),
                "{}",
                AuditInfo.Create(TestIds.MembershipId)));

        Assert.Equal("Event end time must be greater than start time.", ex.Message);
    }

    [Fact]
    public void Restore_WithNullAuditInfo_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            Event.Restore(
                Guid.NewGuid(),
                TestIds.CompanyId,
                EventTemplateId,
                EventStatusId,
                "Event",
                DateTime.UtcNow,
                DateTime.UtcNow.AddHours(1),
                "{}",
                auditInfo: null!));

        Assert.Equal("auditInfo", ex.ParamName);
    }

    [Theory]
    [InlineData(10, 30, true)]
    [InlineData(9, 60, false)]
    [InlineData(11, 30, true)]
    [InlineData(12, 30, false)]
    [InlineData(8, 60, false)]
    public void Overlaps_ReturnsExpectedResult(int startHour, int durationMinutes, bool expected)
    {
        var existingEvent = Event.Restore(
            Guid.NewGuid(),
            TestIds.CompanyId,
            EventTemplateId,
            EventStatusId,
            "Event",
            new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 1, 2, 12, 0, 0, DateTimeKind.Utc),
            "{}",
            AuditInfo.Create(TestIds.MembershipId));

        var candidateStartedAt = new DateTime(2026, 1, 2, startHour, 0, 0, DateTimeKind.Utc);
        var result = existingEvent.Overlaps(
            candidateStartedAt,
            candidateStartedAt.AddMinutes(durationMinutes));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void SetStatus_WithValidStatusId_UpdatesStatusAndAuditInfo()
    {
        var existingEvent = CreateEvent();
        var statusId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();

        existingEvent.SetStatus(statusId, membershipId);

        Assert.Equal(statusId, existingEvent.CurrentStatusId);
        Assert.Equal(membershipId, existingEvent.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void AssignExecutor_WithValidId_AssignsExecutorAndUpdatesAuditInfo()
    {
        var existingEvent = CreateEvent();
        var executorId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();

        existingEvent.AssignExecutor(executorId, membershipId);

        Assert.Equal(executorId, existingEvent.ExecutorId);
        Assert.Equal(membershipId, existingEvent.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void AssignExecutor_WithEmptyId_ThrowsArgumentException()
    {
        var existingEvent = CreateEvent();

        var exception = Assert.Throws<ArgumentException>(() =>
            existingEvent.AssignExecutor(Guid.Empty, TestIds.MembershipId));

        Assert.Equal("executorId", exception.ParamName);
    }

    [Fact]
    public void SetStatus_WithEmptyStatusId_ThrowsArgumentException()
    {
        var existingEvent = CreateEvent();

        var ex = Assert.Throws<ArgumentException>(() =>
            existingEvent.SetStatus(Guid.Empty, TestIds.MembershipId));

        Assert.Equal("statusId", ex.ParamName);
    }

    [Fact]
    public void SetFieldValue_WithMissingExistingValue_CreatesFieldValue()
    {
        var (template, field) = CreateTemplateWithField();
        var existingEvent = CreateEvent(template.Id);
        var membershipId = Guid.NewGuid();

        var (fieldValue, isCreated) = existingEvent.SetFieldValue(
            template,
            field,
            existingValue: null,
            value: "customer",
            membershipId);

        Assert.True(isCreated);
        Assert.Equal(FieldValueOwnerType.Event, fieldValue.OwnerType);
        Assert.Equal(existingEvent.Id, fieldValue.OwnerId);
        Assert.Equal(existingEvent.CompanyId, fieldValue.CompanyId);
        Assert.Equal(field.Id, fieldValue.FieldId);
        Assert.Equal("customer", fieldValue.GetValue());
        Assert.Equal(membershipId, existingEvent.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void SetFieldValue_WithExistingValue_UpdatesFieldValue()
    {
        var (template, field) = CreateTemplateWithField();
        var existingEvent = CreateEvent(template.Id);
        var existingValue = FieldValue.Create(
            existingEvent.CompanyId,
            FieldValueOwnerType.Event,
            existingEvent.Id,
            field.Id);
        existingValue.SetRawValues("old", null, null, null, null, null);

        var (fieldValue, isCreated) = existingEvent.SetFieldValue(
            template,
            field,
            existingValue,
            "new",
            TestIds.MembershipId);

        Assert.False(isCreated);
        Assert.Same(existingValue, fieldValue);
        Assert.Equal("new", fieldValue.GetValue());
    }

    [Fact]
    public void SetFieldValue_WithTemplateFromAnotherEvent_ThrowsValidationException()
    {
        var (template, field) = CreateTemplateWithField();
        var existingEvent = CreateEvent(templateId: Guid.NewGuid());

        var ex = Assert.Throws<ValidationException>(() =>
            existingEvent.SetFieldValue(template, field, existingValue: null, value: "new"));

        Assert.Equal("Event template does not belong to event", ex.Message);
    }

    [Fact]
    public void SetFieldValue_WithTemplateFromAnotherCompany_ThrowsValidationException()
    {
        var (template, field) = CreateTemplateWithField(companyId: TestIds.AnotherCompanyId);
        var restoredEvent = Event.Restore(
            Guid.NewGuid(),
            TestIds.CompanyId,
            template.Id,
            EventStatusId,
            "Event",
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            "{}",
            AuditInfo.Create(TestIds.MembershipId));

        var ex = Assert.Throws<ValidationException>(() =>
            restoredEvent.SetFieldValue(template, field, existingValue: null, value: "new"));

        Assert.Equal("Event template belongs to another company", ex.Message);
    }

    [Fact]
    public void SetFieldValue_WithFieldFromAnotherTemplate_ThrowsValidationException()
    {
        var (template, field) = CreateTemplateWithField();
        var existingEvent = CreateEvent(template.Id);
        var anotherTemplateField = FieldDefinition.Create(
            field.Key,
            field.Name,
            field.Description,
            field.IsRequired,
            field.Config,
            order: 0);

        var ex = Assert.Throws<ValidationException>(() =>
            existingEvent.SetFieldValue(template, anotherTemplateField, existingValue: null, value: "new"));

        Assert.Equal("Field does not belong to event template", ex.Message);
    }

    [Theory]
    [InlineData(FieldValueOwnerType.Product, true, true, true, "Field value owner type is invalid")]
    [InlineData(FieldValueOwnerType.Event, false, true, true, "Field value belongs to another owner")]
    [InlineData(FieldValueOwnerType.Event, true, false, true, "Field value belongs to another company")]
    [InlineData(FieldValueOwnerType.Event, true, true, false, "Field value belongs to another field")]
    public void SetFieldValue_WithFieldValueThatDoesNotBelongToEvent_ThrowsValidationException(
        FieldValueOwnerType ownerType,
        bool sameOwner,
        bool sameCompany,
        bool sameField,
        string expectedMessage)
    {
        var (template, field) = CreateTemplateWithField();
        var existingEvent = CreateEvent(template.Id);
        var existingValue = FieldValue.Create(
            sameCompany ? existingEvent.CompanyId : TestIds.AnotherCompanyId,
            ownerType,
            sameOwner ? existingEvent.Id : Guid.NewGuid(),
            sameField ? field.Id : Guid.NewGuid());
        existingValue.SetRawValues("old", null, null, null, null, null);

        var ex = Assert.Throws<ValidationException>(() =>
            existingEvent.SetFieldValue(template, field, existingValue, "new"));

        Assert.Equal(expectedMessage, ex.Message);
        Assert.Equal("old", existingValue.GetValue());
    }

    private static EventTemplate CreateTemplate()
    {
        return EventTemplate.Restore(
            EventTemplateId,
            TestIds.CompanyId,
            "Installation",
            description: null,
            version: 1,
            isDefault: false,
            AuditInfo.Create(TestIds.MembershipId));
    }

    private static (EventTemplate Template, FieldDefinition Field) CreateTemplateWithField(
        Guid? templateId = null,
        Guid? companyId = null)
    {
        var id = templateId ?? EventTemplateId;
        var field = FieldDefinition.Create(
            "customer",
            "Customer",
            description: null,
            isRequired: false,
            config: new TextFieldConfig(),
            order: 0);
        var template = EventTemplate.Restore(
            id,
            companyId ?? TestIds.CompanyId,
            "Installation",
            description: null,
            version: 1,
            isDefault: false,
            AuditInfo.Create(TestIds.MembershipId),
            [field]);

        return (template, field);
    }

    private static Event CreateEvent(Guid? templateId = null)
    {
        return Event.Restore(
            Guid.NewGuid(),
            TestIds.CompanyId,
            templateId ?? EventTemplateId,
            EventStatusId,
            "Event",
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            "{}",
            AuditInfo.Create(TestIds.MembershipId));
    }
}
