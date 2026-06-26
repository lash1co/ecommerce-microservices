namespace Ecommerce.Notification.Domain.Notifications;

public sealed class EmailMessage
{
    private EmailMessage()
    {
    }

    public EmailMessage(Guid id, string recipient, string subject, string htmlBody, DateTimeOffset createdOnUtc)
    {
        Id = id;
        Recipient = recipient;
        Subject = subject;
        HtmlBody = htmlBody;
        CreatedOnUtc = createdOnUtc;
        NextAttemptOnUtc = createdOnUtc;
    }

    public Guid Id { get; private set; }
    public string Recipient { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;
    public string HtmlBody { get; private set; } = string.Empty;
    public DateTimeOffset CreatedOnUtc { get; private set; }
    public DateTimeOffset NextAttemptOnUtc { get; private set; }
    public DateTimeOffset? SentOnUtc { get; private set; }
    public int Attempts { get; private set; }
    public string? Error { get; private set; }

    public void MarkAsSent(DateTimeOffset sentOnUtc)
    {
        SentOnUtc = sentOnUtc;
        Attempts++;
        Error = null;
    }

    public void MarkAsFailed(string error, DateTimeOffset attemptedOnUtc)
    {
        Attempts++;
        Error = error;
        var delaySeconds = Math.Min(5 * Math.Pow(2, Attempts - 1), 300);
        NextAttemptOnUtc = attemptedOnUtc.AddSeconds(delaySeconds);
    }
}
