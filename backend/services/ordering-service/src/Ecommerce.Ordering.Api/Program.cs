using System.Text;
using System.Text.Json.Serialization;
using Ecommerce.Ordering.Api;
using Ecommerce.Ordering.Application;
using Ecommerce.Ordering.Infrastructure;
using Ecommerce.Ordering.Infrastructure.Persistence;
using Ecommerce.BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders(); builder.Logging.AddConsole();
builder.AddEcommerceObservability();
builder.Services.AddProblemDetails(); builder.Services.AddExceptionHandler<OrderingExceptionHandler>();
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOrderingApplication(); builder.Services.AddOrderingInfrastructure(builder.Configuration);
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException("JWT options are missing.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new()
{
    ValidateIssuer = true, ValidateAudience = true, ValidateIssuerSigningKey = true, ValidateLifetime = true,
    ValidIssuer = jwt.Issuer, ValidAudience = jwt.Audience,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)), ClockSkew = TimeSpan.FromMinutes(1)
});
builder.Services.AddAuthorization();
var app = builder.Build();
await OrderingDatabaseInitializer.InitializeAsync(app.Services);
app.UseExceptionHandler(); app.UseAuthentication(); app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { service = "ordering-service", status = "healthy", timestampUtc = DateTimeOffset.UtcNow }));
app.MapOrderingEndpoints(); app.Run();
