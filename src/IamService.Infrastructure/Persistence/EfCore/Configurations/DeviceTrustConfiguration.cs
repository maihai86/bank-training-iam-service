using IamService.Domain.Aggregates.DeviceTrust;
using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IamService.Infrastructure.Persistence.EfCore.Configurations;

public sealed class DeviceTrustConfiguration : IEntityTypeConfiguration<DeviceTrust>
{
    public void Configure(EntityTypeBuilder<DeviceTrust> builder)
    {
        builder.ToTable("device_trusts");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
            .HasConversion(id => id.Value, value => DeviceId.From(value))
            .HasColumnName("id");

        builder.Property(d => d.UserId)
            .HasConversion(id => id.Value, value => UserId.From(value))
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(d => d.DeviceName).HasColumnName("device_name").HasMaxLength(255).IsRequired();
        builder.Property(d => d.DeviceFingerprint).HasColumnName("device_fingerprint").HasMaxLength(512).IsRequired();
        builder.Property(d => d.TrustedAt).HasColumnName("trusted_at").IsRequired();
        builder.Property(d => d.RevokedAt).HasColumnName("revoked_at");

        builder.Property(d => d.Version).HasColumnName("version").IsConcurrencyToken();

        builder.HasIndex(d => d.UserId);
        builder.HasIndex(d => new { d.UserId, d.DeviceFingerprint });

        builder.Ignore(d => d.DomainEvents);
        builder.Ignore(d => d.IsTrusted);
    }
}
