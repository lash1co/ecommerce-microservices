using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Commands;

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
