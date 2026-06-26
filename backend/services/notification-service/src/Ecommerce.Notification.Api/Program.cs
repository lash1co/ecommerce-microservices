using Ecommerce.Notification.Infrastructure;
using Ecommerce.Notification.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddNotificationInfrastructure(builder.Configuration);

var app = builder.Build();

await NotificationDatabaseInitializer.InitializeAsync(app.Services);

app.MapGet("/health", () => Results.Ok(new
{
    service = "notification-service",
    status = "healthy",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapGet("/api/notifications/version", () => Results.Ok(new
{
    service = "notification-service",
    version = "0.1.0"
}));

app.Run();
