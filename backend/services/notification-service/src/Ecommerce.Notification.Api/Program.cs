using Ecommerce.Notification.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNotificationInfrastructure();

var app = builder.Build();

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
