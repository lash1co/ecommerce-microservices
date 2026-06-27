namespace Ecommerce.Inventory.Infrastructure.Outbox;

public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    public int BatchSize { get; init; } = 20;
    public int PollingIntervalSeconds { get; init; } = 5;
    public int RetryIntervalSeconds { get; init; } = 30;
}
