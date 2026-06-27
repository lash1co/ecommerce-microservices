using Ecommerce.Inventory.Application.Abstractions;
using Ecommerce.Inventory.Application.Common;
using Ecommerce.Inventory.Contracts.IntegrationEvents;
using Ecommerce.Inventory.Domain.Reservations;
using MediatR;

namespace Ecommerce.Inventory.Application.Reservations;

public sealed record ReleaseStockCommand(Guid OrderId) : IRequest<StockReservationResponse>;
public sealed record CommitStockCommand(Guid OrderId) : IRequest<StockReservationResponse>;

internal sealed class ReleaseStockCommandHandler(IInventoryRepository repository)
    : IRequestHandler<ReleaseStockCommand, StockReservationResponse>
{
    public async Task<StockReservationResponse> Handle(
        ReleaseStockCommand request,
        CancellationToken cancellationToken)
    {
        var reservation = await GetReservationAsync(repository, request.OrderId, cancellationToken);
        if (reservation.Status == ReservationStatus.Released)
        {
            return ReservationMapper.ToResponse(reservation);
        }

        var items = await GetItemsByProductAsync(repository, reservation, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        foreach (var line in reservation.Lines)
        {
            items[line.ProductId].Release(line.Quantity, now);
        }

        reservation.Release(now);
        var integrationEvent = new StockReleasedIntegrationEvent(Guid.NewGuid(), now, request.OrderId);
        await repository.AddOutboxMessageAsync(OutboxMessageFactory.Create(integrationEvent), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return ReservationMapper.ToResponse(reservation);
    }

    internal static async Task<StockReservation> GetReservationAsync(
        IInventoryRepository repository,
        Guid orderId,
        CancellationToken cancellationToken)
    {
        return await repository.GetReservationByOrderIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException("Stock reservation was not found.");
    }

    internal static async Task<IReadOnlyDictionary<Guid, Domain.Items.InventoryItem>> GetItemsByProductAsync(
        IInventoryRepository repository,
        StockReservation reservation,
        CancellationToken cancellationToken)
    {
        var productIds = reservation.Lines.Select(line => line.ProductId).ToArray();
        var items = await repository.GetItemsAsync(productIds, cancellationToken);
        return items.ToDictionary(item => item.ProductId);
    }
}

internal sealed class CommitStockCommandHandler(IInventoryRepository repository)
    : IRequestHandler<CommitStockCommand, StockReservationResponse>
{
    public async Task<StockReservationResponse> Handle(
        CommitStockCommand request,
        CancellationToken cancellationToken)
    {
        var reservation = await ReleaseStockCommandHandler.GetReservationAsync(
            repository,
            request.OrderId,
            cancellationToken);
        if (reservation.Status == ReservationStatus.Committed)
        {
            return ReservationMapper.ToResponse(reservation);
        }

        var items = await ReleaseStockCommandHandler.GetItemsByProductAsync(
            repository,
            reservation,
            cancellationToken);
        var now = DateTimeOffset.UtcNow;
        foreach (var line in reservation.Lines)
        {
            items[line.ProductId].Commit(line.Quantity, now);
        }

        reservation.Commit(now);
        var integrationEvent = new StockCommittedIntegrationEvent(Guid.NewGuid(), now, request.OrderId);
        await repository.AddOutboxMessageAsync(OutboxMessageFactory.Create(integrationEvent), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return ReservationMapper.ToResponse(reservation);
    }
}
