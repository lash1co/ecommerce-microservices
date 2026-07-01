using System.Text;
using System.Text.Json.Serialization;
using Ecommerce.Payment.Api;
using Ecommerce.Payment.Application;
using Ecommerce.Payment.Infrastructure;
using Ecommerce.Payment.Infrastructure.Persistence;
using Ecommerce.BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args); builder.Logging.ClearProviders(); builder.Logging.AddConsole(); builder.AddEcommerceObservability(); builder.Services.AddProblemDetails(); builder.Services.AddExceptionHandler<PaymentExceptionHandler>(); builder.Services.ConfigureHttpJsonOptions(value => value.SerializerOptions.Converters.Add(new JsonStringEnumConverter())); builder.Services.AddPaymentApplication(); builder.Services.AddPaymentInfrastructure(builder.Configuration);
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException("JWT options are missing.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new() { ValidateIssuer = true, ValidateAudience = true, ValidateIssuerSigningKey = true, ValidateLifetime = true, ValidIssuer = jwt.Issuer, ValidAudience = jwt.Audience, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)), ClockSkew = TimeSpan.FromMinutes(1) }); builder.Services.AddAuthorization();
var app = builder.Build(); await PaymentDatabaseInitializer.InitializeAsync(app.Services); app.UseExceptionHandler(); app.UseAuthentication(); app.UseAuthorization(); app.MapGet("/health", () => Results.Ok(new { service = "payment-service", status = "healthy", timestampUtc = DateTimeOffset.UtcNow })); app.MapPaymentEndpoints(); app.Run();
