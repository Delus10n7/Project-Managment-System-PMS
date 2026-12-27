using Microsoft.OpenApi;

namespace PMS.API.Extensions;

/// <summary>
/// Настройка Swagger/OpenAPI с поддержкой Bearer-аутентификации.
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Регистрирует генератор OpenAPI-документа и UI с описанием JWT Bearer.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <returns>Та же коллекция сервисов для продолжения настройки.</returns>
    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "PMS API",
                Version = "v1",
                Description = "Система управления проектами с учётом рабочего времени.",
            });

            // Кнопка Authorize в Swagger UI: клиент вводит access-токен.
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Введите JWT access-токен (без префикса 'Bearer ').",
            });

            // В Swashbuckle 10 security requirement задаётся через делегат.
            // Ссылка на схему — OpenApiSecuritySchemeReference (а не OpenApiReference).
            options.AddSecurityRequirement(document =>
            {
                var schemeRef = new OpenApiSecuritySchemeReference("Bearer", document);
                return new OpenApiSecurityRequirement
                {
                    [schemeRef] = new List<string>(),
                };
            });
        });

        return services;
    }
}
