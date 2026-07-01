using System.Text;
using Ecommerce.Notification.Api;
using Ecommerce.Notification.Application;
using Ecommerce.Notification.Infrastructure;
using Ecommerce.Notification.Infrastructure.Persistence;
using Ecommerce.BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.AddEcommerceObservability();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<NotificationExceptionHandler>();
builder.Services.AddNotificationApplication();
builder.Services.AddNotificationInfrastructure(builder.Configuration);

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT options are missing.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new()
{
    ValidateIssuer = true, ValidateAudience = true, ValidateIssuerSigningKey = true, ValidateLifetime = true,
    ValidIssuer = jwt.Issuer, ValidAudience = jwt.Audience,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)), ClockSkew = TimeSpan.FromMinutes(1)
});
builder.Services.AddAuthorization();

var app = builder.Build();

await NotificationDatabaseInitializer.InitializeAsync(app.Services);

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new
{
    service = "notification-service",
    status = "healthy",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapNotificationEndpoints();

app.Run();
