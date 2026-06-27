using Ecommerce.Inventory.Domain.Common;

namespace Ecommerce.Inventory.Domain.Reservations;

public sealed class StockReservation
{
    private readonly List<StockReservationLine> _lines = [];

    private StockReservation()
    {
    }

    public StockReservation(
        Guid id,
        Guid orderId,
        IEnumerable<(Guid ProductId, int Quantity)> lines,
        DateTimeOffset createdOnUtc)
    {
        if (orderId == Guid.Empty)
        {
            throw new InventoryDomainException("Order is required for a stock reservation.");
        }

        Id = id;
        OrderId = orderId;
        Status = ReservationStatus.Active;
        CreatedOnUtc = createdOnUtc;
        UpdatedOnUtc = createdOnUtc;

        foreach (var line in lines)
        {
            _lines.Add(new StockReservationLine(id, line.ProductId, line.Quantity));
        }

        if (_lines.Count == 0)
        {
            throw new InventoryDomainException("A stock reservation requires at least one line.");
        }
    }

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; private set; }
    public DateTimeOffset UpdatedOnUtc { get; private set; }
    public IReadOnlyCollection<StockReservationLine> Lines => _lines.AsReadOnly();

    public void Release(DateTimeOffset updatedOnUtc)
    {
        if (Status == ReservationStatus.Released)
        {
            return;
        }

        if (Status == ReservationStatus.Committed)
        {
            throw new InventoryDomainException("Committed stock cannot be released.");
        }

        Status = ReservationStatus.Released;
        UpdatedOnUtc = updatedOnUtc;
    }

    public void Commit(DateTimeOffset updatedOnUtc)
    {
        if (Status == ReservationStatus.Committed)
        {
            return;
        }

        if (Status == ReservationStatus.Released)
        {
            throw new InventoryDomainException("Released stock cannot be committed.");
        }

        Status = ReservationStatus.Committed;
        UpdatedOnUtc = updatedOnUtc;
    }
}
