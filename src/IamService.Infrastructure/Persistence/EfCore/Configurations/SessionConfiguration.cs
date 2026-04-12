using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IamService.Infrastructure.Persistence.EfCore.Configurations;

public sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .HasConversion(id => id.Value, value => SessionId.From(value))
            .HasColumnName("id");

        builder.Property(s => s.UserId)
            .HasConversion(id => id.Value, value => UserId.From(value))
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(s => s.DeviceId).HasColumnName("device_id").HasMaxLength(255);
        builder.Property(s => s.IpAddress).HasColumnName("ip_address").HasMaxLength(45).IsRequired();
        builder.Property(s => s.UserAgent).HasColumnName("user_agent").HasMaxLength(512);
        builder.Property(s => s.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(s => s.ExpiresAt).HasColumnName("expires_at").IsRequired();
        builder.Property(s => s.RevokedAt).HasColumnName("revoked_at");

        builder.Property(s => s.Version).HasColumnName("version").IsConcurrencyToken();

        builder.HasIndex(s => s.UserId);

        builder.Ignore(s => s.DomainEvents);
        builder.Ignore(s => s.IsRevoked);
        builder.Ignore(s => s.IsExpired);
        builder.Ignore(s => s.IsActive);
    }
}
