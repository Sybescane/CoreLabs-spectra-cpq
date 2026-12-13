using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Events;

public class EventStatusTests
{
    private static readonly Guid EventTemplateId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<EventStatus>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesStatus()
    {
        var status = EventStatus.Create(
            EventTemplateId,
            TestIds.CompanyId,
            "  Draft  ",
            "  gray  ",
            isStarted: true,
            isFinal: false);

        Assert.NotEqual(Guid.Empty, status.Id);
        Assert.Equal(EventTemplateId, status.EventTemplateId);
        Assert.Equal(TestIds.CompanyId, status.CompanyId);
        Assert.Equal("Draft", status.Name);
        Assert.Equal("gray", status.Color);
        Assert.True(status.IsStarted);
        Assert.False(status.IsFinal);
        Assert.Empty(status.AllowedTransitionIds);
    }

    [Theory]
    [MemberData(nameof(InvalidCreateArguments))]
    public void Create_WithInvalidArguments_ThrowsArgumentException(
        Guid eventTemplateId,
        Guid companyId,
        string name,
        string color,
        string expectedParamName)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            EventStatus.Create(
                eventTemplateId,
                companyId,
                name,
                color));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    public static TheoryData<Guid, Guid, string, string, string> InvalidCreateArguments()
    {
        return new TheoryData<Guid, Guid, string, string, string>
        {
            { Guid.Empty, TestIds.CompanyId, "Draft", "gray", "eventTemplateId" },
            { EventTemplateId, Guid.Empty, "Draft", "gray", "companyId" },
            { EventTemplateId, TestIds.CompanyId, "", "gray", "name" },
            { EventTemplateId, TestIds.CompanyId, "   ", "gray", "name" },
            { EventTemplateId, TestIds.CompanyId, "Draft", "", "color" },
            { EventTemplateId, TestIds.CompanyId, "Draft", "   ", "color" }
        };
    }

    [Fact]
    public void Restore_WithValues_RestoresStatus()
    {
        var id = Guid.NewGuid();

        var status = EventStatus.Restore(
            id,
            EventTemplateId,
            TestIds.CompanyId,
            "Approved",
            "green",
            isStarted: false,
            isFinal: true);

        Assert.Equal(id, status.Id);
        Assert.Equal(EventTemplateId, status.EventTemplateId);
        Assert.Equal(TestIds.CompanyId, status.CompanyId);
        Assert.Equal("Approved", status.Name);
        Assert.Equal("green", status.Color);
        Assert.False(status.IsStarted);
        Assert.True(status.IsFinal);
    }

    [Fact]
    public void CreateDraft_CreatesStartedDraftStatus()
    {
        var status = EventStatus.CreateDraft(EventTemplateId, TestIds.CompanyId);

        Assert.Equal("Черновик", status.Name);
        Assert.Equal(EventStatus.DraftColor, status.Color);
        Assert.True(status.IsStarted);
        Assert.False(status.IsFinal);
    }

    [Fact]
    public void CreateCompleted_CreatesFinalCompletedStatus()
    {
        var status = EventStatus.CreateCompleted(EventTemplateId, TestIds.CompanyId);

        Assert.Equal("Завершён", status.Name);
        Assert.Equal(EventStatus.CompletedColor, status.Color);
        Assert.False(status.IsStarted);
        Assert.True(status.IsFinal);
    }

    [Fact]
    public void Update_ChangesNameColorAndFlags()
    {
        var status = CreateStatus();

        status.Update("  Done  ", "  green  ", isStarted: true, isFinal: true);

        Assert.Equal("Done", status.Name);
        Assert.Equal("green", status.Color);
        Assert.True(status.IsStarted);
        Assert.True(status.IsFinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithBlankName_ThrowsInvalidOperationException(string? name)
    {
        var status = CreateStatus();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            status.Rename(name!));

        Assert.Equal("Название статуса пустое", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeColor_WithBlankColor_ThrowsInvalidOperationException(string? color)
    {
        var status = CreateStatus();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            status.ChangeColor(color!));

        Assert.Equal("Цвет статуса пустой", ex.Message);
    }

    [Fact]
    public void AllowTransitionTo_AddsTargetAndExposesTargetId()
    {
        var source = CreateStatus(name: "Draft");
        var target = CreateStatus(name: "Done");

        source.AllowTransitionTo(target.Id);

        Assert.Equal([target.Id], source.AllowedTransitionIds);
        Assert.True(source.CanTransitionTo(target.Id));
    }

    [Fact]
    public void AllowTransitionTo_WithSameTargetTwice_AddsOnlyOnce()
    {
        var source = CreateStatus(name: "Draft");
        var target = CreateStatus(name: "Done");

        source.AllowTransitionTo(target.Id);
        source.AllowTransitionTo(target.Id);

        Assert.Single(source.AllowedTransitionIds);
    }

    [Fact]
    public void AllowTransitionTo_Self_ThrowsInvalidOperationException()
    {
        var status = CreateStatus();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            status.AllowTransitionTo(status.Id));

        Assert.Equal("Нельзя сделать переход в самого себя", ex.Message);
    }

    [Fact]
    public void RemoveTransitionTo_WithExistingTarget_RemovesTransition()
    {
        var source = CreateStatus(name: "Draft");
        var target = CreateStatus(name: "Done");
        source.AllowTransitionTo(target.Id);

        source.RemoveTransitionTo(target.Id);

        Assert.Empty(source.AllowedTransitionIds);
        Assert.False(source.CanTransitionTo(target.Id));
    }

    [Fact]
    public void RemoveTransitionTo_WithUnknownTarget_DoesNothing()
    {
        var source = CreateStatus(name: "Draft");
        var target = CreateStatus(name: "Done");
        source.AllowTransitionTo(target.Id);

        source.RemoveTransitionTo(Guid.NewGuid());

        Assert.Single(source.AllowedTransitionIds);
    }

    private static EventStatus CreateStatus(string name = "Status")
    {
        return EventStatus.Create(
            EventTemplateId,
            TestIds.CompanyId,
            name,
            "gray");
    }
}
