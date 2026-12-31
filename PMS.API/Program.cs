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
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// SignalR-хаб. Клиенты подключаются к ws(s)://<host>/hubs/notifications?access_token=<jwt>.
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
