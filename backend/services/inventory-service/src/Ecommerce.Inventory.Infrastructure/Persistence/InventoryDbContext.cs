using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.Inventory.Domain.Items;
using Ecommerce.Inventory.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Inventory.Infrastructure.Persistence;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<StockReservation> StockReservations => Set<StockReservation>();
    public DbSet<StockReservationLine> StockReservationLines => Set<StockReservationLine>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("inventory");

        builder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("InventoryItems");
            entity.HasKey(item => item.ProductId);
            entity.Ignore(item => item.QuantityAvailable);
            entity.Property(item => item.Version).IsRowVersion();
        });

        builder.Entity<StockReservation>(entity =>
        {
            entity.ToTable("StockReservations");
            entity.HasKey(reservation => reservation.Id);
            entity.HasIndex(reservation => reservation.OrderId).IsUnique();
            entity.Property(reservation => reservation.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
            entity.HasMany(reservation => reservation.Lines)
                .WithOne()
                .HasForeignKey(line => line.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(reservation => reservation.Lines)
                .HasField("_lines")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        builder.Entity<StockReservationLine>(entity =>
        {
            entity.ToTable("StockReservationLines");
            entity.HasKey(line => new { line.ReservationId, line.ProductId });
        });

        builder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("OutboxMessages");
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Type).HasMaxLength(300).IsRequired();
            entity.Property(message => message.Content).IsRequired();
            entity.Property(message => message.Error).HasMaxLength(1000);
            entity.HasIndex(message => message.ProcessedOnUtc);
        });

        builder.Entity<InboxMessage>(entity =>
        {
            entity.ToTable("InboxMessages");
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Type).HasMaxLength(300).IsRequired();
        });
    }
}
