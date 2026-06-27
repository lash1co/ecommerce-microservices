using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Ordering.Domain.Orders;

namespace Ecommerce.Ordering.Application.Abstractions;

public interface IOrderRepository
{
    Task<Order?> GetAsync(Guid orderId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Order>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken);
    Task AddAsync(Order order, CancellationToken cancellationToken);
    Task<bool> InboxContainsAsync(Guid messageId, CancellationToken cancellationToken);
    void AddInbox(InboxMessage message);
    void AddOutbox(OutboxMessage message);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
