using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using PaymentEntity = Ecommerce.Payment.Domain.Payments.Payment;

namespace Ecommerce.Payment.Application.Abstractions;
public interface IPaymentRepository
{
    Task<PaymentEntity?> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken);
    Task AddAsync(PaymentEntity payment, CancellationToken cancellationToken);
    Task<bool> InboxContainsAsync(Guid id, CancellationToken cancellationToken);
    void AddInbox(InboxMessage message);
    void AddOutbox(OutboxMessage message);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
