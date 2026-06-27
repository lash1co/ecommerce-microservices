using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Ordering.Application.Abstractions;
using Ecommerce.Ordering.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Ordering.Infrastructure.Persistence;

internal sealed class OrderRepository(OrderingDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetAsync(Guid orderId, CancellationToken cancellationToken) =>
        dbContext.Orders.Include(order => order.Items).SingleOrDefaultAsync(order => order.Id == orderId, cancellationToken);
    public async Task<IReadOnlyCollection<Order>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        await dbContext.Orders.Include(order => order.Items).Where(order => order.CustomerId == customerId)
            .OrderByDescending(order => order.CreatedOnUtc).ToArrayAsync(cancellationToken);
    public Task AddAsync(Order order, CancellationToken cancellationToken) => dbContext.Orders.AddAsync(order, cancellationToken).AsTask();
    public Task<bool> InboxContainsAsync(Guid messageId, CancellationToken cancellationToken) =>
        dbContext.InboxMessages.AnyAsync(message => message.Id == messageId, cancellationToken);
    public void AddInbox(InboxMessage message) => dbContext.InboxMessages.Add(message);
    public void AddOutbox(OutboxMessage message) => dbContext.OutboxMessages.Add(message);
    public Task SaveChangesAsync(CancellationToken cancellationToken) => dbContext.SaveChangesAsync(cancellationToken);
}
