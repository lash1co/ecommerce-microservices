namespace Ecommerce.Identity.Application.Authentication;

public sealed record RegisterCustomerRequest(
    string Email,
    string Password,
    string FullName,
    string ConfirmationBaseUrl);

public sealed record RegisterCustomerResponse(
    Guid UserId,
    string Email,
    string ConfirmationUrl);

public sealed record ConfirmEmailRequest(Guid UserId, string Token);

public sealed record ConfirmEmailResponse(Guid UserId, string EmailConfirmedMessage);

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(
    Guid UserId,
    string Email,
    string FullName,
    IReadOnlyCollection<string> Roles,
    string AccessToken,
    DateTimeOffset ExpiresOnUtc);

public sealed record UserProfileResponse(
    Guid UserId,
    string Email,
    string FullName,
    bool EmailConfirmed,
    IReadOnlyCollection<string> Roles);
