namespace Ecommerce.Identity.Infrastructure.Outbox;

public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    public int BatchSize { get; init; } = 20;
    public int PollingIntervalSeconds { get; init; } = 5;
}
