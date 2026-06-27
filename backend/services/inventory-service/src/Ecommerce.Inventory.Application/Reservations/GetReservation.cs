using Ecommerce.Inventory.Application.Abstractions;
using Ecommerce.Inventory.Application.Common;
using MediatR;

namespace Ecommerce.Inventory.Application.Reservations;

public sealed record GetReservationQuery(Guid OrderId) : IRequest<StockReservationResponse>;

internal sealed class GetReservationQueryHandler(IInventoryRepository repository)
    : IRequestHandler<GetReservationQuery, StockReservationResponse>
{
    public async Task<StockReservationResponse> Handle(
        GetReservationQuery request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetReservationByOrderIdAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException("Stock reservation was not found.");
        return ReservationMapper.ToResponse(reservation);
    }
}
