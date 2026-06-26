namespace Ecommerce.Identity.Infrastructure.Authentication;

public sealed class AdminUserOptions
{
    public const string SectionName = "AdminUser";

    public string Email { get; init; } = "admin@ecommerce.local";

    public string Password { get; init; } = "Admin12345!";

    public string FullName { get; init; } = "Ecommerce Admin";
}
