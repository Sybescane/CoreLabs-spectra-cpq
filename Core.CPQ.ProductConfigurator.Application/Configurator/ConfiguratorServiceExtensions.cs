using Core.CPQ.ProductConfigurator.Domain.Fields.Builders;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.Application.Configurator;

public static class ConfiguratorServiceExtensions
{
    public static IServiceCollection AddConfigurator(this IServiceCollection services)
    {
        services.AddFieldConfigBuilders();
        services.AddFieldConfigValidators();
        services.AddScoped<FieldConfigValidatorRegistry>();
        services.AddScoped<FieldSchemaValidator>();
        return services;
    }
    
    private static IServiceCollection AddFieldConfigBuilders(this IServiceCollection services)
    {
        var registryDescriptor = ServiceDescriptor.Singleton<FieldConfigBuilderRegistry>(sp =>
        {
            var registry = new FieldConfigBuilderRegistry(sp);

            var builderTypes = typeof(FieldConfigBuilderBase).Assembly
                .GetTypes()
                .Where(t => !t.IsAbstract && typeof(FieldConfigBuilderBase).IsAssignableFrom(t));

            foreach (var type in builderTypes)
            {
                var instance = (FieldConfigBuilderBase)Activator.CreateInstance(type)!;
                var config = instance.Build();

                registry.AddBuilder(type, config.Type);
            }

            return registry;
        });

        services.Add(registryDescriptor);
        return services;
    }

    private static IServiceCollection AddFieldConfigValidators(
        this IServiceCollection services)
    {
        RegisterValidators<IFieldValueValidator>(services);
        RegisterValidators<IFieldSchemaValidator>(services);
        
        return services;
    }

    private static void RegisterValidators<TValidator>(IServiceCollection services)
    {
        var validatorInterface = typeof(TValidator);

        var validatorTypes = validatorInterface.Assembly
            .GetTypes()
            .Where(t =>
                !t.IsAbstract &&
                !t.IsInterface &&
                validatorInterface.IsAssignableFrom(t));

        foreach (var type in validatorTypes)
            services.AddScoped(validatorInterface, type);
    }
}
