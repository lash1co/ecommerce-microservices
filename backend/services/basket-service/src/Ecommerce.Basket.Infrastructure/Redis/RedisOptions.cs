namespace Ecommerce.Basket.Infrastructure.Redis;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public string ConnectionString { get; init; } = "localhost:6379";
    public string KeyPrefix { get; init; } = "ecommerce";
    public int BasketExpirationDays { get; init; } = 30;
    public int LockExpirationSeconds { get; init; } = 10;
    public int LockWaitMilliseconds { get; init; } = 2000;
}
