using Ecommerce.Identity.Application.Abstractions;
using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Commands;

internal sealed class RegisterCustomerCommandHandler(IUserAccountService userAccountService)
    : IRequestHandler<RegisterCustomerCommand, RegisterCustomerResponse>
{
    public Task<RegisterCustomerResponse> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        var registerRequest = new RegisterCustomerRequest(
            request.Email,
            request.Password,
            request.FullName,
            request.ConfirmationBaseUrl);

        return userAccountService.RegisterCustomerAsync(registerRequest, cancellationToken);
    }
}
