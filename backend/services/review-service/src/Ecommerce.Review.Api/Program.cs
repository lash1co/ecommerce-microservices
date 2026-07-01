using System.Text;
using Ecommerce.Review.Api;
using Ecommerce.Review.Application;
using Ecommerce.Review.Infrastructure;
using Ecommerce.Review.Infrastructure.Persistence;
using Ecommerce.BuildingBlocks.Observability;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args); builder.Logging.ClearProviders(); builder.Logging.AddConsole(); builder.AddEcommerceObservability(); builder.Services.AddProblemDetails(); builder.Services.AddExceptionHandler<ReviewExceptionHandler>(); builder.Services.AddReviewApplication(); builder.Services.AddReviewInfrastructure(builder.Configuration);
var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException("JWT options are missing.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new() { ValidateIssuer = true, ValidateAudience = true, ValidateIssuerSigningKey = true, ValidateLifetime = true, ValidIssuer = jwt.Issuer, ValidAudience = jwt.Audience, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)), ClockSkew = TimeSpan.FromMinutes(1) }); builder.Services.AddAuthorization();
var app = builder.Build(); await ReviewDatabaseInitializer.InitializeAsync(app.Services); app.UseExceptionHandler(); app.UseAuthentication(); app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { service = "review-service", status = "healthy", timestampUtc = DateTimeOffset.UtcNow })); app.MapReviewEndpoints(); app.Run();
