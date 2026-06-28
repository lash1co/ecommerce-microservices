using Ecommerce.Notification.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Notification.Infrastructure.Persistence;

public sealed class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options)
{
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
    public DbSet<EmailMessage> EmailMessages => Set<EmailMessage>();
    public DbSet<CustomerContact> CustomerContacts => Set<CustomerContact>();
    public DbSet<CustomerNotification> CustomerNotifications => Set<CustomerNotification>();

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

        builder.Entity<CustomerContact>(entity =>
        {
            entity.ToTable("CustomerContacts"); entity.HasKey(contact => contact.CustomerId);
            entity.Property(contact => contact.Email).HasMaxLength(320).IsRequired();
        });

        builder.Entity<CustomerNotification>(entity =>
        {
            entity.ToTable("CustomerNotifications"); entity.HasKey(notification => notification.Id);
            entity.Property(notification => notification.Type).HasMaxLength(100).IsRequired();
            entity.Property(notification => notification.Title).HasMaxLength(200).IsRequired();
            entity.Property(notification => notification.Message).HasMaxLength(1000).IsRequired();
            entity.HasIndex(notification => new { notification.CustomerId, notification.CreatedOnUtc });
        });
    }
}
