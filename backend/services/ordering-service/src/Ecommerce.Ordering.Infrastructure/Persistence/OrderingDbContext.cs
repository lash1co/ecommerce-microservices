using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Ordering.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Ordering.Infrastructure.Persistence;

public sealed class OrderingDbContext(DbContextOptions<OrderingDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("ordering");
        builder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders"); entity.HasKey(order => order.Id);
            entity.Property(order => order.Currency).HasMaxLength(3).IsRequired();
            entity.Property(order => order.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(order => order.CancellationReason).HasMaxLength(500);
            entity.Ignore(order => order.Total);
            entity.HasIndex(order => new { order.CustomerId, order.CreatedOnUtc });
            entity.HasMany(order => order.Items).WithOne().HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(order => order.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        builder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems"); entity.HasKey(item => new { item.OrderId, item.ProductId });
            entity.Property(item => item.Title).HasMaxLength(200).IsRequired();
            entity.Property(item => item.UnitPrice).HasPrecision(18, 2);
            entity.Ignore(item => item.LineTotal);
        });
        builder.Entity<InboxMessage>(entity =>
        {
            entity.ToTable("InboxMessages"); entity.HasKey(message => message.Id);
            entity.Property(message => message.Type).HasMaxLength(300).IsRequired();
        });
        builder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("OutboxMessages"); entity.HasKey(message => message.Id);
            entity.Property(message => message.Type).HasMaxLength(300).IsRequired();
            entity.Property(message => message.Content).IsRequired();
            entity.Property(message => message.Error).HasMaxLength(1000);
            entity.HasIndex(message => message.ProcessedOnUtc);
        });
    }
}
