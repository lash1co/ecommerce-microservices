using Ecommerce.Inventory.Domain.Common;
using Ecommerce.Inventory.Domain.Reservations;
using Xunit;

namespace Ecommerce.Inventory.Domain.Tests;

public sealed class StockReservationTests
{
    [Fact]
    public void Create_StartsActiveWithLines()
    {
        var reservation = CreateReservation();

        Assert.Equal(ReservationStatus.Active, reservation.Status);
        Assert.Single(reservation.Lines);
    }

    [Fact]
    public void Commit_AfterRelease_IsRejected()
    {
        var reservation = CreateReservation();
        reservation.Release(DateTimeOffset.UtcNow);

        Assert.Throws<InventoryDomainException>(() => reservation.Commit(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Release_IsIdempotent()
    {
        var reservation = CreateReservation();
        reservation.Release(DateTimeOffset.UtcNow);

        reservation.Release(DateTimeOffset.UtcNow);

        Assert.Equal(ReservationStatus.Released, reservation.Status);
    }

    private static StockReservation CreateReservation()
    {
        return new StockReservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [(Guid.NewGuid(), 2)],
            DateTimeOffset.UtcNow);
    }
}
