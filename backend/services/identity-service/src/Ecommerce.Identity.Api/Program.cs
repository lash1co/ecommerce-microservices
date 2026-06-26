using Ecommerce.Identity.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentityInfrastructure();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    service = "identity-service",
    status = "healthy",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapGet("/api/identity/version", () => Results.Ok(new
{
    service = "identity-service",
    version = "0.1.0"
}));

app.Run();
