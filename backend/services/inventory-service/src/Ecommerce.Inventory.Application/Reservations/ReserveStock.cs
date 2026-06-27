using Ecommerce.Inventory.Application.Abstractions;
using Ecommerce.Inventory.Application.Common;
using Ecommerce.Inventory.Contracts.IntegrationEvents;
using Ecommerce.Inventory.Domain.Common;
using Ecommerce.Inventory.Domain.Reservations;
using MediatR;

namespace Ecommerce.Inventory.Application.Reservations;

public sealed record StockReservationLineRequest(Guid ProductId, int Quantity);
public sealed record ReserveStockCommand(
    Guid OrderId,
    IReadOnlyCollection<StockReservationLineRequest> Lines) : IRequest<StockReservationResponse>;

internal sealed class ReserveStockCommandHandler(IInventoryRepository repository)
    : IRequestHandler<ReserveStockCommand, StockReservationResponse>
{
    public async Task<StockReservationResponse> Handle(
        ReserveStockCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedLines = request.Lines
            .GroupBy(line => line.ProductId)
            .Select(group => new StockReservationLineRequest(group.Key, group.Sum(line => line.Quantity)))
            .OrderBy(line => line.ProductId)
            .ToArray();

        var existing = await repository.GetReservationByOrderIdAsync(request.OrderId, cancellationToken);
        if (existing is not null)
        {
            EnsureSameLines(existing, normalizedLines);
            if (existing.Status == ReservationStatus.Released)
            {
                throw new ConflictException("The order reservation was already released.");
            }

            return ReservationMapper.ToResponse(existing);
        }

        var productIds = normalizedLines.Select(line => line.ProductId).ToArray();
        var items = await repository.GetItemsAsync(productIds, cancellationToken);
        var itemsByProduct = items.ToDictionary(item => item.ProductId);
        var missingProduct = productIds.FirstOrDefault(productId => !itemsByProduct.ContainsKey(productId));
        if (missingProduct != Guid.Empty)
        {
            throw new NotFoundException($"Inventory item for product {missingProduct} was not found.");
        }

        var insufficientLine = normalizedLines.FirstOrDefault(line =>
            itemsByProduct[line.ProductId].QuantityAvailable < line.Quantity);
        if (insufficientLine is not null)
        {
            throw new InventoryDomainException(
                $"Product {insufficientLine.ProductId} does not have enough available stock.");
        }

        var now = DateTimeOffset.UtcNow;
        foreach (var line in normalizedLines)
        {
            itemsByProduct[line.ProductId].Reserve(line.Quantity, now);
        }

        var reservation = new StockReservation(
            Guid.NewGuid(),
            request.OrderId,
            normalizedLines.Select(line => (line.ProductId, line.Quantity)),
            now);
        var integrationEvent = new StockReservedIntegrationEvent(Guid.NewGuid(), now, request.OrderId);

        await repository.AddReservationAsync(reservation, cancellationToken);
        await repository.AddOutboxMessageAsync(OutboxMessageFactory.Create(integrationEvent), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return ReservationMapper.ToResponse(reservation);
    }

    private static void EnsureSameLines(
        StockReservation reservation,
        IReadOnlyCollection<StockReservationLineRequest> requestedLines)
    {
        var existing = reservation.Lines.OrderBy(line => line.ProductId).ToArray();
        if (existing.Length != requestedLines.Count || existing.Zip(requestedLines)
                .Any(pair => pair.First.ProductId != pair.Second.ProductId ||
                             pair.First.Quantity != pair.Second.Quantity))
        {
            throw new ConflictException("The order ID is already associated with a different reservation.");
        }
    }
}
