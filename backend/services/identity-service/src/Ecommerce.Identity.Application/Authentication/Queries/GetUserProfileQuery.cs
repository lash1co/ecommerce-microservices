using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Queries;

public sealed record GetUserProfileQuery(Guid UserId) : IRequest<UserProfileResponse?>;
