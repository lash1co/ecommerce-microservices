using System.Text;
using Ecommerce.Basket.Api;
using Ecommerce.Basket.Application;
using Ecommerce.Basket.Infrastructure;
using Ecommerce.BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.AddEcommerceObservability();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BasketExceptionHandler>();
builder.Services.AddBasketApplication();
builder.Services.AddBasketInfrastructure(builder.Configuration);

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT options are not configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", async (IConnectionMultiplexer redis) =>
{
    try
    {
        var latency = await redis.GetDatabase().PingAsync();
        return Results.Ok(new
        {
            service = "basket-service",
            status = "healthy",
            redisLatencyMilliseconds = latency.TotalMilliseconds,
            timestampUtc = DateTimeOffset.UtcNow
        });
    }
    catch (RedisException)
    {
        return Results.Json(new
        {
            service = "basket-service",
            status = "unhealthy",
            timestampUtc = DateTimeOffset.UtcNow
        }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});
app.MapBasketEndpoints();

app.Run();
