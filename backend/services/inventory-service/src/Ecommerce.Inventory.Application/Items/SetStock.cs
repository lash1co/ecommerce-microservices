using Ecommerce.Inventory.Application.Abstractions;
using Ecommerce.Inventory.Domain.Items;
using MediatR;

namespace Ecommerce.Inventory.Application.Items;

public sealed record SetStockCommand(Guid ProductId, int QuantityOnHand) : IRequest<InventoryItemResponse>;

internal sealed class SetStockCommandHandler(IInventoryRepository repository)
    : IRequestHandler<SetStockCommand, InventoryItemResponse>
{
    public async Task<InventoryItemResponse> Handle(SetStockCommand request, CancellationToken cancellationToken)
    {
        var item = await repository.GetItemAsync(request.ProductId, cancellationToken);
        if (item is null)
        {
            item = new InventoryItem(request.ProductId, request.QuantityOnHand, DateTimeOffset.UtcNow);
            await repository.AddItemAsync(item, cancellationToken);
        }
        else
        {
            item.SetStock(request.QuantityOnHand, DateTimeOffset.UtcNow);
        }

        await repository.SaveChangesAsync(cancellationToken);
        return ToResponse(item);
    }

    internal static InventoryItemResponse ToResponse(InventoryItem item)
    {
        return new InventoryItemResponse(
            item.ProductId,
            item.QuantityOnHand,
            item.QuantityReserved,
            item.QuantityAvailable,
            item.UpdatedOnUtc);
    }
}
