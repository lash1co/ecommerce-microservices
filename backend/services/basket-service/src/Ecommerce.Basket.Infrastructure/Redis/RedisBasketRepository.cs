using System.Text.Json;
using Ecommerce.Basket.Application.Abstractions;
using Ecommerce.Basket.Application.Common;
using Ecommerce.Basket.Domain.Baskets;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Ecommerce.Basket.Infrastructure.Redis;

internal sealed class RedisBasketRepository(
    IConnectionMultiplexer connection,
    IOptions<RedisOptions> options) : IBasketRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly RedisOptions _options = options.Value;

    public async Task<ShoppingBasket> GetAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var database = connection.GetDatabase();
        var key = GetBasketKey(customerId);
        var value = await database.StringGetAsync(key);
        if (value.IsNullOrEmpty)
        {
            return new ShoppingBasket(customerId, DateTimeOffset.UtcNow);
        }

        await database.KeyExpireAsync(key, GetBasketExpiration());
        return Deserialize(value.ToString(), customerId);
    }

    public async Task<ShoppingBasket> UpdateAsync(
        Guid customerId,
        Action<ShoppingBasket> mutation,
        CancellationToken cancellationToken)
    {
        var database = connection.GetDatabase();
        var lockKey = GetLockKey(customerId);
        var lockToken = await AcquireLockAsync(database, lockKey, cancellationToken);

        try
        {
            var basketKey = GetBasketKey(customerId);
            var value = await database.StringGetAsync(basketKey);
            var basket = value.IsNullOrEmpty
                ? new ShoppingBasket(customerId, DateTimeOffset.UtcNow)
                : Deserialize(value.ToString(), customerId);

            mutation(basket);
            var document = new BasketDocument(
                basket.CustomerId,
                basket.Items.Select(item => new BasketItemDocument(
                    item.ProductId,
                    item.Title,
                    item.UnitPrice,
                    item.Currency,
                    item.ImageUrl,
                    item.Quantity)).ToArray(),
                basket.UpdatedOnUtc);
            var json = JsonSerializer.Serialize(document, SerializerOptions);
            await database.StringSetAsync(basketKey, json, GetBasketExpiration());
            return basket;
        }
        finally
        {
            await database.LockReleaseAsync(lockKey, lockToken);
        }
    }

    public async Task DeleteAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var database = connection.GetDatabase();
        var lockKey = GetLockKey(customerId);
        var lockToken = await AcquireLockAsync(database, lockKey, cancellationToken);
        try
        {
            await database.KeyDeleteAsync(GetBasketKey(customerId));
        }
        finally
        {
            await database.LockReleaseAsync(lockKey, lockToken);
        }
    }

    private ShoppingBasket Deserialize(string json, Guid expectedCustomerId)
    {
        var document = JsonSerializer.Deserialize<BasketDocument>(json, SerializerOptions)
            ?? throw new InvalidOperationException("The basket stored in Redis is invalid.");
        if (document.CustomerId != expectedCustomerId)
        {
            throw new InvalidOperationException("The basket owner does not match its Redis key.");
        }

        var items = document.Items.Select(item => new BasketItem(
            item.ProductId,
            item.Title,
            item.UnitPrice,
            item.Currency,
            item.ImageUrl,
            item.Quantity));
        return ShoppingBasket.Restore(document.CustomerId, items, document.UpdatedOnUtc);
    }

    private string GetBasketKey(Guid customerId) => $"{_options.KeyPrefix}:basket:{customerId:N}";
    private string GetLockKey(Guid customerId) => $"{_options.KeyPrefix}:basket-lock:{customerId:N}";
    private TimeSpan GetBasketExpiration() => TimeSpan.FromDays(_options.BasketExpirationDays);

    private async Task<string> AcquireLockAsync(
        IDatabase database,
        string lockKey,
        CancellationToken cancellationToken)
    {
        var lockToken = Guid.NewGuid().ToString("N");
        var lockExpiration = TimeSpan.FromSeconds(_options.LockExpirationSeconds);
        var deadline = DateTimeOffset.UtcNow.AddMilliseconds(_options.LockWaitMilliseconds);

        while (DateTimeOffset.UtcNow < deadline)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (await database.LockTakeAsync(lockKey, lockToken, lockExpiration))
            {
                return lockToken;
            }

            await Task.Delay(50, cancellationToken);
        }

        throw new BasketBusyException("The basket is being updated. Retry the request.");
    }

    private sealed record BasketDocument(
        Guid CustomerId,
        IReadOnlyCollection<BasketItemDocument> Items,
        DateTimeOffset UpdatedOnUtc);
    private sealed record BasketItemDocument(
        Guid ProductId,
        string Title,
        decimal UnitPrice,
        string Currency,
        string? ImageUrl,
        int Quantity);
}
