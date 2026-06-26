using Ecommerce.Identity.Application.Abstractions;
using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Commands;

internal sealed class ConfirmEmailCommandHandler(IUserAccountService userAccountService)
    : IRequestHandler<ConfirmEmailCommand, ConfirmEmailResponse>
{
    public Task<ConfirmEmailResponse> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        return userAccountService.ConfirmEmailAsync(
            new ConfirmEmailRequest(request.UserId, request.Token),
            cancellationToken);
    }
}
