using Ecommerce.Inventory.Domain.Common;

namespace Ecommerce.Inventory.Domain.Reservations;

public sealed class StockReservationLine
{
    private StockReservationLine()
    {
    }

    internal StockReservationLine(Guid reservationId, Guid productId, int quantity)
    {
        if (productId == Guid.Empty || quantity <= 0)
        {
            throw new InventoryDomainException("Reservation lines require a product and positive quantity.");
        }

        ReservationId = reservationId;
        ProductId = productId;
        Quantity = quantity;
    }

    public Guid ReservationId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
}
