using System.Security.Claims;
using System.Text;
using Ecommerce.Identity.Application;
using Ecommerce.Identity.Application.Authentication.Commands;
using Ecommerce.Identity.Application.Authentication.Queries;
using Ecommerce.Identity.Infrastructure.Authentication;
using Ecommerce.Identity.Infrastructure;
using Ecommerce.Identity.Infrastructure.Persistence;
using Ecommerce.BuildingBlocks.Observability;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

if (OperatingSystem.IsWindows())
{
    AppContext.SetSwitch("Switch.Microsoft.Data.SqlClient.UseManagedNetworkingOnWindows", true);
}

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.AddEcommerceObservability();

builder.Services.AddIdentityApplication();
builder.Services.AddIdentityInfrastructure(builder.Configuration);

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT options are not configured.");

if (string.IsNullOrWhiteSpace(jwtOptions.Secret))
{
    throw new InvalidOperationException("JWT secret is not configured.");
}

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

await IdentityDatabaseInitializer.InitializeAsync(app.Services);

app.UseAuthentication();
app.UseAuthorization();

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

var auth = app.MapGroup("/api/auth");

auth.MapPost("/register", async (
    RegisterCustomerHttpRequest request,
    ISender sender,
    CancellationToken cancellationToken) =>
{
    var command = new RegisterCustomerCommand(
        request.Email,
        request.Password,
        request.FullName,
        request.ConfirmationBaseUrl);

    var response = await sender.Send(command, cancellationToken);

    return Results.Created($"/api/users/{response.UserId}", response);
});

auth.MapGet("/confirm-email", async (
    Guid userId,
    string token,
    ISender sender,
    CancellationToken cancellationToken) =>
{
    var response = await sender.Send(new ConfirmEmailCommand(userId, token), cancellationToken);

    return Results.Ok(response);
});

auth.MapPost("/login", async (
    LoginHttpRequest request,
    ISender sender,
    CancellationToken cancellationToken) =>
{
    var response = await sender.Send(new LoginCommand(request.Email, request.Password), cancellationToken);

    return Results.Ok(response);
});

auth.MapGet("/me", async (
    ClaimsPrincipal user,
    ISender sender,
    CancellationToken cancellationToken) =>
{
    var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!Guid.TryParse(userIdClaim, out var userId))
    {
        return Results.Unauthorized();
    }

    var response = await sender.Send(new GetUserProfileQuery(userId), cancellationToken);

    return response is null ? Results.NotFound() : Results.Ok(response);
}).RequireAuthorization();

app.Run();

internal sealed record RegisterCustomerHttpRequest(
    string Email,
    string Password,
    string FullName,
    string ConfirmationBaseUrl);

internal sealed record LoginHttpRequest(string Email, string Password);
