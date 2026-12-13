using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Core.CPQ.Framework.Mongo;

public static class MongoExtension
{
    public static IServiceCollection AddCoreMongo(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterMongoDb(configuration);
        
        return services;
    }

    private static void RegisterMongoDb(this IServiceCollection services, IConfiguration configuration)
    {
        var mongoConnectionString = configuration.GetSection("MongoSettings").GetConnectionString("MongoDb");
        var mongoDatabaseName = configuration["MongoSettings:DatabaseName"] 
                                ?? throw new InvalidOperationException("Incorrect database name");
        services.AddSingleton<IMongoClient>(sp => new MongoClient(mongoConnectionString));
        services.AddScoped<IMongoDatabase>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase(mongoDatabaseName);
        });
    }
}
