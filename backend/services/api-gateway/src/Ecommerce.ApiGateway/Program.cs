var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    service = "api-gateway",
    status = "healthy",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapGet("/", () => Results.Ok(new
{
    name = "Ecommerce API Gateway",
    version = "0.1.0"
}));

app.Run();
