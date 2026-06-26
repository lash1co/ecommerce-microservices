using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Identity.Infrastructure.Authentication;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public required string FullName { get; set; }

    public DateTimeOffset CreatedOnUtc { get; set; } = DateTimeOffset.UtcNow;
}
