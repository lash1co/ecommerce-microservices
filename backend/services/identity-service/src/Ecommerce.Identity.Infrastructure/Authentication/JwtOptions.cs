namespace Ecommerce.Identity.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "ecommerce.identity";

    public string Audience { get; init; } = "ecommerce.web";

    public string Secret { get; init; } = string.Empty;

    public int ExpirationMinutes { get; init; } = 60;
}
