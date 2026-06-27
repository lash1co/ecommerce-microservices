using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Payment.Domain.Payments;
using PaymentEntity = Ecommerce.Payment.Domain.Payments.Payment;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Payment.Infrastructure.Persistence;
public sealed class PaymentDbContext(DbContextOptions<PaymentDbContext> options) : DbContext(options)
{
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>(); public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>(); public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<PaymentEntity>(entity => { entity.ToTable("Payments"); entity.HasKey(value => value.Id); entity.HasIndex(value => value.OrderId).IsUnique(); entity.Property(value => value.Amount).HasPrecision(18, 2); entity.Property(value => value.Currency).HasMaxLength(3); entity.Property(value => value.Status).HasConversion<string>().HasMaxLength(30); entity.Property(value => value.FailureReason).HasMaxLength(500); });
        builder.Entity<InboxMessage>(entity => { entity.ToTable("InboxMessages"); entity.HasKey(value => value.Id); entity.Property(value => value.Type).HasMaxLength(300); });
        builder.Entity<OutboxMessage>(entity => { entity.ToTable("OutboxMessages"); entity.HasKey(value => value.Id); entity.Property(value => value.Type).HasMaxLength(300); entity.Property(value => value.Content).HasColumnType("longtext"); entity.Property(value => value.Error).HasMaxLength(1000); entity.HasIndex(value => value.ProcessedOnUtc); });
    }
}
