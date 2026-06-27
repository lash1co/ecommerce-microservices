using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Payment.Application.Abstractions;
using Ecommerce.Payment.Domain.Payments;
using PaymentEntity = Ecommerce.Payment.Domain.Payments.Payment;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Payment.Infrastructure.Persistence;
internal sealed class PaymentRepository(PaymentDbContext db) : IPaymentRepository
{
    public Task<PaymentEntity?> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken) => db.Payments.SingleOrDefaultAsync(value => value.OrderId == orderId, cancellationToken);
    public Task AddAsync(PaymentEntity payment, CancellationToken cancellationToken) => db.Payments.AddAsync(payment, cancellationToken).AsTask();
    public Task<bool> InboxContainsAsync(Guid id, CancellationToken cancellationToken) => db.InboxMessages.AnyAsync(value => value.Id == id, cancellationToken);
    public void AddInbox(InboxMessage message) => db.InboxMessages.Add(message); public void AddOutbox(OutboxMessage message) => db.OutboxMessages.Add(message);
    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
