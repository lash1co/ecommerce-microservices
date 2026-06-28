using Ecommerce.BuildingBlocks.Abstractions.Inbox;
using Ecommerce.BuildingBlocks.Abstractions.Outbox;
using Ecommerce.Review.Domain.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Review.Infrastructure.Persistence;

public sealed class ReviewDbContext(DbContextOptions<ReviewDbContext> options) : DbContext(options)
{
    public DbSet<ProductReview> Reviews => Set<ProductReview>();
    public DbSet<ReviewEligibility> ReviewEligibilities => Set<ReviewEligibility>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("reviews");
        builder.Entity<ProductReview>(entity =>
        {
            entity.ToTable("ProductReviews"); entity.HasKey(review => review.Id);
            entity.HasIndex(review => new { review.OrderId, review.ProductId }).IsUnique();
            entity.HasIndex(review => new { review.ProductId, review.CreatedOnUtc });
            entity.Property(review => review.Comment).HasMaxLength(1000).IsRequired();
        });
        builder.Entity<ReviewEligibility>(entity =>
        {
            entity.ToTable("ReviewEligibilities"); entity.HasKey(value => new { value.OrderId, value.ProductId });
            entity.HasIndex(value => value.CustomerId); entity.Ignore(value => value.IsUsed);
        });
        builder.Entity<InboxMessage>(entity => { entity.ToTable("InboxMessages"); entity.HasKey(value => value.Id); entity.Property(value => value.Type).HasMaxLength(300).IsRequired(); });
        builder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("OutboxMessages"); entity.HasKey(value => value.Id); entity.Property(value => value.Type).HasMaxLength(300).IsRequired();
            entity.Property(value => value.Content).IsRequired(); entity.Property(value => value.Error).HasMaxLength(1000); entity.HasIndex(value => value.ProcessedOnUtc);
        });
    }
}
