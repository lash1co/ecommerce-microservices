using Ecommerce.Notification.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Notification.Infrastructure.Persistence;

public sealed class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options)
{
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
    public DbSet<EmailMessage> EmailMessages => Set<EmailMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<InboxMessage>(entity =>
        {
            entity.ToTable("InboxMessages");
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Type).HasMaxLength(300).IsRequired();
            entity.Property(message => message.ReceivedOnUtc).IsRequired();
        });

        builder.Entity<EmailMessage>(entity =>
        {
            entity.ToTable("EmailMessages");
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Recipient).HasMaxLength(320).IsRequired();
            entity.Property(message => message.Subject).HasMaxLength(300).IsRequired();
            entity.Property(message => message.HtmlBody).IsRequired();
            entity.Property(message => message.Error).HasMaxLength(1000);
            entity.HasIndex(message => new { message.SentOnUtc, message.NextAttemptOnUtc });
        });
    }
}
