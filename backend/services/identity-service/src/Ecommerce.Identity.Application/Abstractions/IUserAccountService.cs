using Ecommerce.Identity.Application.Authentication;

namespace Ecommerce.Identity.Application.Abstractions;

public interface IUserAccountService
{
    Task<RegisterCustomerResponse> RegisterCustomerAsync(RegisterCustomerRequest request, CancellationToken cancellationToken);

    Task<ConfirmEmailResponse> ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken cancellationToken);

    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<UserProfileResponse?> GetProfileAsync(Guid userId, CancellationToken cancellationToken);
}
