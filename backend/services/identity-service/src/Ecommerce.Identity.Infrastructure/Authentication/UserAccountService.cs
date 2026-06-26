using System.Text.Json;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Identity.Application.Abstractions;
using Ecommerce.Identity.Application.Authentication;
using Ecommerce.Identity.Application.IntegrationEvents;
using Ecommerce.Identity.Domain.Users;
using Ecommerce.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Identity.Infrastructure.Authentication;

internal sealed class UserAccountService(
    UserManager<ApplicationUser> userManager,
    IdentityServiceDbContext dbContext,
    JwtTokenFactory jwtTokenFactory) : IUserAccountService
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<RegisterCustomerResponse> RegisterCustomerAsync(
        RegisterCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            CreatedOnUtc = DateTimeOffset.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        EnsureSucceeded(createResult, "Could not create the customer account.");

        var roleResult = await userManager.AddToRoleAsync(user, UserRole.Customer.ToString());
        EnsureSucceeded(roleResult, "Could not assign the customer role.");

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationUrl = BuildConfirmationUrl(request.ConfirmationBaseUrl, user.Id, confirmationToken);

        var integrationEvent = new UserRegisteredIntegrationEvent(
            Guid.NewGuid(),
            DateTimeOffset.UtcNow,
            user.Id,
            email,
            confirmationUrl);

        var outboxMessage = OutboxMessage.FromEvent(
            integrationEvent,
            JsonSerializer.Serialize(integrationEvent, JsonSerializerOptions));

        dbContext.OutboxMessages.Add(outboxMessage);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new RegisterCustomerResponse(user.Id, email, confirmationUrl);
    }

    public async Task<ConfirmEmailResponse> ConfirmEmailAsync(
        ConfirmEmailRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
        {
            throw new InvalidOperationException("User was not found.");
        }

        var result = await userManager.ConfirmEmailAsync(user, request.Token);
        EnsureSucceeded(result, "Could not confirm the email address.");

        await dbContext.SaveChangesAsync(cancellationToken);

        return new ConfirmEmailResponse(user.Id, "Email address confirmed.");
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        if (!user.EmailConfirmed)
        {
            throw new InvalidOperationException("The email address must be confirmed before login.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var (token, expiresOnUtc) = jwtTokenFactory.CreateToken(user, roles.ToArray());

        return new LoginResponse(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            roles.ToArray(),
            token,
            expiresOnUtc);
    }

    public async Task<UserProfileResponse?> GetProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var roles = await userManager.GetRolesAsync(user);

        return new UserProfileResponse(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            user.EmailConfirmed,
            roles.ToArray());
    }

    private static string BuildConfirmationUrl(string baseUrl, Guid userId, string token)
    {
        var separator = baseUrl.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        return $"{baseUrl}{separator}userId={Uri.EscapeDataString(userId.ToString())}&token={Uri.EscapeDataString(token)}";
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException($"{message} {errors}");
    }
}
