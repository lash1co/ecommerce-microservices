using Ecommerce.Inventory.Domain.Reservations;

namespace Ecommerce.Inventory.Application;

public sealed record InventoryItemResponse(
    Guid ProductId,
    int QuantityOnHand,
    int QuantityReserved,
    int QuantityAvailable,
    DateTimeOffset UpdatedOnUtc);

public sealed record ReservationLineResponse(Guid ProductId, int Quantity);

public sealed record StockReservationResponse(
    Guid Id,
    Guid OrderId,
    ReservationStatus Status,
    IReadOnlyCollection<ReservationLineResponse> Lines,
    DateTimeOffset CreatedOnUtc,
    DateTimeOffset UpdatedOnUtc);
