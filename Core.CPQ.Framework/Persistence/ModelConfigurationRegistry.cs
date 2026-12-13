using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Framework.Persistence;

public static class ModelConfigurationRegistry
{
    private static readonly List<Action<ModelBuilder>> Configs = [];

    public static void Register(Action<ModelBuilder> config)
    {
        Configs.Add(config);
    }

    public static void Apply(ModelBuilder builder)
    {
        foreach (var config in Configs)
        {
            config(builder);
        }
    }
}