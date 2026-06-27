using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Inventory.Application.Abstractions;
using Ecommerce.Inventory.Application.Common;
using Ecommerce.Inventory.Domain.Items;
using Ecommerce.Inventory.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Inventory.Infrastructure.Persistence;

internal sealed class InventoryRepository(InventoryDbContext dbContext) : IInventoryRepository
{
    public Task<InventoryItem?> GetItemAsync(Guid productId, CancellationToken cancellationToken)
    {
        return dbContext.InventoryItems.FirstOrDefaultAsync(item => item.ProductId == productId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<InventoryItem>> GetItemsAsync(
        IReadOnlyCollection<Guid> productIds,
        CancellationToken cancellationToken)
    {
        return await dbContext.InventoryItems
            .Where(item => productIds.Contains(item.ProductId))
            .OrderBy(item => item.ProductId)
            .ToArrayAsync(cancellationToken);
    }

    public Task AddItemAsync(InventoryItem item, CancellationToken cancellationToken)
    {
        return dbContext.InventoryItems.AddAsync(item, cancellationToken).AsTask();
    }

    public Task<StockReservation?> GetReservationByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        return dbContext.StockReservations
            .Include(reservation => reservation.Lines)
            .FirstOrDefaultAsync(reservation => reservation.OrderId == orderId, cancellationToken);
    }

    public Task AddReservationAsync(StockReservation reservation, CancellationToken cancellationToken)
    {
        return dbContext.StockReservations.AddAsync(reservation, cancellationToken).AsTask();
    }

    public Task AddOutboxMessageAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        return dbContext.OutboxMessages.AddAsync(message, cancellationToken).AsTask();
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyException(
                "Inventory changed while the operation was running. Retry the request.",
                exception);
        }
    }
}
