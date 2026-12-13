using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Core.CPQ.ProductConfigurator.Contract.Queries.Event;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Core.CPQ.ProductConfigurator.IntegrationTests.Services;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Handlers.Event;

public sealed class EventHandlerIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task Commands_and_queries_manage_event_lifecycle()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var executorId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        Fixture.Services.GetRequiredService<TestMembershipDirectoryService>().AddMember(new MemberDto
        {
            Id = executorId,
            CompanyId = companyId,
            Fio = "Иванов Иван Иванович",
            Email = "executor@example.com"
        });

        var seed = await SeedTemplateAsync(companyId, membershipId);
        var startedAt = new DateTimeOffset(
            2026,
            1,
            2,
            12,
            0,
            0,
            TimeSpan.FromHours(3));

        var eventId = await SendAsync(new CreateEventCommand(
            Context: CurrentRequestContext,
            StartedAt: startedAt,
            EndsAt: startedAt.AddMinutes(90),
            EventData: new Dictionary<string, object?>
            {
                [seed.TextFieldKey] = "Created customer"
            },
            EventTemplateId: seed.TemplateId));

        var created = await QueryAsync(new GetEventQuery(CurrentCompanyContext, eventId));
        Assert.NotNull(created);
        Assert.Equal(eventId, created.Id);
        Assert.Equal(seed.TemplateId, created.TemplateId);
        Assert.Equal(startedAt.UtcDateTime, created.StartedAt);
        Assert.Equal(startedAt.AddMinutes(90).UtcDateTime, created.EndsAt);
        Assert.Equal(seed.DraftStatusId, created.Status!.Id);
        Assert.Equal("Created customer", Assert.Single(created.Fields).Value);

        await SendAsync(new AssignExecutorToEventCommand(CurrentRequestContext, eventId, executorId));

        var calendarEvents = await QueryAsync(new GetEventsShortQuery(
            CurrentCompanyContext,
            startedAt.AddHours(-1),
            startedAt.AddHours(2)));
        var calendarEvent = Assert.Single(calendarEvents, x => x.Id == eventId);
        Assert.Equal(executorId, calendarEvent.ExecutorId);
        Assert.Equal("Иванов Иван Иванович", calendarEvent.ExecutorFio);

        await SendAsync(new UpdateEventFieldValueCommand(
            CurrentRequestContext,
            eventId,
            seed.TextFieldId,
            "Updated customer"));

        var updated = await QueryAsync(new GetEventQuery(CurrentCompanyContext, eventId));
        Assert.Equal("Updated customer", Assert.Single(updated!.Fields).Value);

        var transitions = await QueryAsync(
            new GetAvailableEventStatusTransitionsQuery(CurrentCompanyContext, eventId));
        var transition = Assert.Single(transitions);
        Assert.Equal(seed.CompletedStatusId, transition.Id);

        await SendAsync(new UpdateEventStatusCommand(CurrentRequestContext, eventId, seed.CompletedStatusId));

        var completed = await QueryAsync(new GetEventQuery(CurrentCompanyContext, eventId));
        Assert.Equal(seed.CompletedStatusId, completed!.Status!.Id);
        Assert.True(completed.Status.IsFinal);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            SendAsync(new UpdateEventStatusCommand(CurrentRequestContext, eventId, seed.DraftStatusId)));
        Assert.Equal("Переход запрещён", exception.Message);

        await SendAsync(new DeleteEventCommand(CurrentCompanyContext, eventId));

        await Assert.ThrowsAsync<NotFoundException>(() =>
            QueryAsync(new GetEventQuery(CurrentCompanyContext, eventId)));

        await using var verificationScope = Fixture.CreateAsyncScope();
        var db = verificationScope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();
        Assert.False(await db.Set<FieldValueEntity>().AnyAsync(x =>
            x.OwnerType == FieldValueOwnerType.Event &&
            x.OwnerId == eventId));
    }

    [Fact]
    public async Task Assign_executor_rejects_overlapping_event()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var executorId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        Fixture.Services.GetRequiredService<TestMembershipDirectoryService>().AddMember(new MemberDto
        {
            Id = executorId,
            CompanyId = companyId,
            Fio = "Петров Пётр Петрович",
            Email = "executor@example.com"
        });

        var seed = await SeedTemplateAsync(companyId, membershipId);
        var firstEventId = await SendAsync(new CreateEventCommand(
            CurrentRequestContext,
            seed.TemplateId,
            new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 1, 2, 11, 0, 0, DateTimeKind.Utc),
            null));
        var secondEventId = await SendAsync(new CreateEventCommand(
            CurrentRequestContext,
            seed.TemplateId,
            new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 1, 2, 12, 0, 0, DateTimeKind.Utc),
            null));

        await SendAsync(new AssignExecutorToEventCommand(CurrentRequestContext, firstEventId, executorId));

        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            SendAsync(new AssignExecutorToEventCommand(CurrentRequestContext, secondEventId, executorId)));

        Assert.Equal("Executor has another event in the specified period.", exception.Message);
    }

    [Fact]
    public async Task Assign_executor_rejects_user_from_another_company()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var executorId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        Fixture.Services.GetRequiredService<TestMembershipDirectoryService>().AddMember(new MemberDto
        {
            Id = executorId,
            CompanyId = Guid.NewGuid(),
            Fio = "Чужой пользователь",
            Email = "external@example.com"
        });

        var seed = await SeedTemplateAsync(companyId, membershipId);
        var eventId = await SendAsync(new CreateEventCommand(
            CurrentRequestContext,
            seed.TemplateId,
            new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc),
            null));

        await Assert.ThrowsAsync<NotFoundException>(() =>
            SendAsync(new AssignExecutorToEventCommand(CurrentRequestContext, eventId, executorId)));
    }

    [Fact]
    public async Task Delete_rejects_event_from_another_company()
    {
        var ownerCompanyId = Guid.NewGuid();
        var ownerUserId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, ownerUserId);

        var seed = await SeedTemplateAsync(ownerCompanyId, ownerUserId);
        var eventId = await SendAsync(new CreateEventCommand(
            Context: CurrentRequestContext,
            StartedAt: new DateTime(2026, 1, 2, 9, 0, 0, DateTimeKind.Utc),
            EndsAt: new DateTime(2026, 1, 2, 10, 0, 0, DateTimeKind.Utc),
            EventData: null,
            EventTemplateId: seed.TemplateId));

        SetCurrentMember(Guid.NewGuid(), Guid.NewGuid());

        await Assert.ThrowsAsync<NotFoundException<DomainEvent>>(() =>
            SendAsync(new DeleteEventCommand(CurrentCompanyContext, eventId)));
    }

    private async Task<ProductConfiguratorServiceTestData.EventTemplateSeed> SeedTemplateAsync(
        Guid companyId,
        Guid membershipId)
    {
        await using var scope = Fixture.CreateAsyncScope();
        return await ProductConfiguratorServiceTestData.SeedEventTemplateAsync(
            scope.ServiceProvider,
            companyId,
            membershipId);
    }
}
