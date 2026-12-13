namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

internal static class MaterializerAssert
{
    public static void CanCreate<T>() where T : class
    {
        var instance = Activator.CreateInstance(
            typeof(T),
            nonPublic: true);

        Assert.NotNull(instance);
    }
}
