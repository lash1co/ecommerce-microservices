namespace Ecommerce.Ordering.Infrastructure.Outbox;
public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";
    public int PollingIntervalSeconds { get; init; } = 2;
    public int RetryIntervalSeconds { get; init; } = 5;
    public int BatchSize { get; init; } = 20;
}
