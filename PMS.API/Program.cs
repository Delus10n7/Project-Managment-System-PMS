using Microsoft.OpenApi;

using Swashbuckle.AspNetCore.Swagger;

using PMS.API.Extensions;
using PMS.API.Hubs;
using PMS.Application;
using PMS.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// --- Слои приложения ---
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// --- HTTP-специфика ---
builder.Services.AddHttpContextAccessor();
builder.Services.AddJwtAuthentication(builder.Configuration);

// --- SignalR + фоновые уведомления о дедлайнах ---
builder.Services.AddNotifications();

// --- Контроллеры и Swagger ---
builder.Services.AddControllers();
builder.Services.AddSwaggerWithJwt();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Автоматический экспорт swagger.json в файл при старте API.
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var swaggerProvider = scope.ServiceProvider.GetRequiredService<ISwaggerProvider>();
            var document = swaggerProvider.GetSwagger("v1");

            var json = document
                .SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_0)
                .GetAwaiter()
                .GetResult();

            var outputPath = Path.GetFullPath(Path.Combine(
                app.Environment.ContentRootPath,
                "..",
                "PMS.ApiClient",
                "swagger.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            File.WriteAllText(outputPath, json, System.Text.Encoding.UTF8);

            app.Logger.LogInformation("swagger.json экспортирован: {Path}", outputPath);
        }
        catch (Exception ex)
        {
            app.Logger.LogError(ex, "Не удалось экспортировать swagger.json");
        }
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// SignalR-хаб.
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
