using Ecommerce.Inventory.Application.Abstractions;
using Ecommerce.Inventory.Application.Common;
using MediatR;

namespace Ecommerce.Inventory.Application.Items;

public sealed record GetInventoryItemQuery(Guid ProductId) : IRequest<InventoryItemResponse>;

internal sealed class GetInventoryItemQueryHandler(IInventoryRepository repository)
    : IRequestHandler<GetInventoryItemQuery, InventoryItemResponse>
{
    public async Task<InventoryItemResponse> Handle(
        GetInventoryItemQuery request,
        CancellationToken cancellationToken)
    {
        var item = await repository.GetItemAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Inventory item was not found.");
        return SetStockCommandHandler.ToResponse(item);
    }
}
