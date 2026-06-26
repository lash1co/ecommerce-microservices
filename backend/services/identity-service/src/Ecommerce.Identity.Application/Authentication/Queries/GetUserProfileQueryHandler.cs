using Ecommerce.Identity.Application.Abstractions;
using MediatR;

namespace Ecommerce.Identity.Application.Authentication.Queries;

internal sealed class GetUserProfileQueryHandler(IUserAccountService userAccountService)
    : IRequestHandler<GetUserProfileQuery, UserProfileResponse?>
{
    public Task<UserProfileResponse?> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        return userAccountService.GetProfileAsync(request.UserId, cancellationToken);
    }
}
