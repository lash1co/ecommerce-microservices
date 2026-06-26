using Ecommerce.Identity.Application.Abstractions;
using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Commands;

internal sealed class LoginCommandHandler(IUserAccountService userAccountService)
    : IRequestHandler<LoginCommand, LoginResponse>
{
    public Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return userAccountService.LoginAsync(new LoginRequest(request.Email, request.Password), cancellationToken);
    }
}
