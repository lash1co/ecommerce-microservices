namespace Ecommerce.Notification.Infrastructure.Email;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 1025;
    public string FromAddress { get; init; } = "no-reply@ecommerce.local";
    public string FromName { get; init; } = "Ecommerce";
    public string? UserName { get; init; }
    public string? Password { get; init; }
    public bool UseSsl { get; init; }
}
