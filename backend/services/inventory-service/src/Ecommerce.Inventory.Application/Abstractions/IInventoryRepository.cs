using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Inventory.Domain.Items;
using Ecommerce.Inventory.Domain.Reservations;

namespace Ecommerce.Inventory.Application.Abstractions;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetItemAsync(Guid productId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<InventoryItem>> GetItemsAsync(
        IReadOnlyCollection<Guid> productIds,
        CancellationToken cancellationToken);
    Task AddItemAsync(InventoryItem item, CancellationToken cancellationToken);
    Task<StockReservation?> GetReservationByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task AddReservationAsync(StockReservation reservation, CancellationToken cancellationToken);
    Task AddOutboxMessageAsync(OutboxMessage message, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
