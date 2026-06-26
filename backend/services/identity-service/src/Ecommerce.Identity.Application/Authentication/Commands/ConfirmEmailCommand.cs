using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Commands;

public sealed record ConfirmEmailCommand(Guid UserId, string Token) : IRequest<ConfirmEmailResponse>;
