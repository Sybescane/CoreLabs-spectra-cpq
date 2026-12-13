using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.Application.Configurator;

public class FieldConfigBuilderRegistry(IServiceProvider serviceProvider)
{
    private readonly Dictionary<FieldType, Type> _builderMap = new();

    internal void AddBuilder(Type builderType, FieldType fieldType)
    {
        _builderMap[fieldType] = builderType;
    }

    public FieldConfigBuilderBase GetBuilder(FieldType fieldType)
    {
        if (!_builderMap.TryGetValue(fieldType, out var builderType))
            throw new NotSupportedException($"No builder found for field type: {fieldType}");

        return (FieldConfigBuilderBase)serviceProvider.GetRequiredService(builderType);
    }
}
