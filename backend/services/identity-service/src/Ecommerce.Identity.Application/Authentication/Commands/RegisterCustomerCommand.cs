using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Commands;

public sealed record RegisterCustomerCommand(
    string Email,
    string Password,
    string FullName,
    string ConfirmationBaseUrl) : IRequest<RegisterCustomerResponse>;
