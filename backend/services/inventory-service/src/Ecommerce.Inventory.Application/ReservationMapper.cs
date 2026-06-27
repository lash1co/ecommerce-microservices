using Ecommerce.Inventory.Domain.Reservations;

namespace Ecommerce.Inventory.Application;

internal static class ReservationMapper
{
    public static StockReservationResponse ToResponse(StockReservation reservation)
    {
        return new StockReservationResponse(
            reservation.Id,
            reservation.OrderId,
            reservation.Status,
            reservation.Lines
                .Select(line => new ReservationLineResponse(line.ProductId, line.Quantity))
                .ToArray(),
            reservation.CreatedOnUtc,
            reservation.UpdatedOnUtc);
    }
}
