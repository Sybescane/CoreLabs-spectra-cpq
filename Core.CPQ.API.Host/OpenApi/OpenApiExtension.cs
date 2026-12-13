using Microsoft.OpenApi.Models;

namespace Core.CPQ.API.Host.OpenApi;

public static class OpenApiExtension
{
    public static void UseOpenApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
            });
        }
    }

    public static void AddCoreOpenApi(this IServiceCollection services)
    {
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
            c.CustomSchemaIds(GetSchemaId);
            c.EnableAnnotations();
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "Введите JWT токен в формате: Bearer {token}",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer"
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
        });
    }

    private static string GetSchemaId(Type type)
    {
        if (!type.IsGenericType)
            return (type.FullName ?? type.Name).Replace('.', '_').Replace('+', '_');

        var genericArguments = string.Join("_", type.GetGenericArguments().Select(GetSchemaId));
        var genericTypeName = type.GetGenericTypeDefinition().FullName ?? type.Name;
        var typeNameWithoutArity = genericTypeName.Split('`')[0];

        return $"{typeNameWithoutArity.Replace('.', '_').Replace('+', '_')}_{genericArguments}";
    }
}
