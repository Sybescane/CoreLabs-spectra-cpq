using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders;

public class OrderCommentTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<OrderComment>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesComment()
    {
        var beforeCreate = DateTime.UtcNow;

        var comment = OrderComment.Create(
            TestIds.CompanyId,
            TestIds.OrderId,
            "  {\"text\":\"hello\"}  ",
            TestIds.MembershipId,
            "Alice");

        Assert.NotEqual(Guid.Empty, comment.Id);
        Assert.Equal(TestIds.CompanyId, comment.CompanyId);
        Assert.Equal(TestIds.OrderId, comment.OrderId);
        Assert.Equal("{\"text\":\"hello\"}", comment.ContentJson);
        Assert.Equal(TestIds.MembershipId, comment.AuthorId);
        Assert.Equal("Alice", comment.AuthorName);
        Assert.False(comment.IsDeleted);
        Assert.InRange(comment.CreatedAt, beforeCreate, DateTime.UtcNow);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankContent_ThrowsArgumentException(string? contentJson)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            OrderComment.Create(
                TestIds.CompanyId,
                TestIds.OrderId,
                contentJson!,
                TestIds.MembershipId,
                "Alice"));

        Assert.Equal("contentJson", ex.ParamName);
    }

    [Fact]
    public void Create_WithNullAuthorName_CreatesComment()
    {
        var comment = OrderComment.Create(
            TestIds.CompanyId,
            TestIds.OrderId,
            "{}",
            TestIds.MembershipId,
            authorName: null);

        Assert.Null(comment.AuthorName);
    }

    [Fact]
    public void Restore_WithValues_RestoresComment()
    {
        var id = Guid.NewGuid();
        var createdAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

        var comment = OrderComment.Restore(
            id,
            TestIds.CompanyId,
            TestIds.OrderId,
            "{\"text\":\"restored\"}",
            TestIds.MembershipId,
            "Alice",
            createdAt,
            isDeleted: true);

        Assert.Equal(id, comment.Id);
        Assert.Equal(TestIds.CompanyId, comment.CompanyId);
        Assert.Equal(TestIds.OrderId, comment.OrderId);
        Assert.Equal("{\"text\":\"restored\"}", comment.ContentJson);
        Assert.Equal(TestIds.MembershipId, comment.AuthorId);
        Assert.Equal("Alice", comment.AuthorName);
        Assert.Equal(createdAt, comment.CreatedAt);
        Assert.True(comment.IsDeleted);
    }
}
