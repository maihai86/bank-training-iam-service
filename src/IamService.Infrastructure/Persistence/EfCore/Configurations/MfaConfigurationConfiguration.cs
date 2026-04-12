using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IamService.Infrastructure.Persistence.EfCore.Configurations;

public sealed class MfaConfigurationConfiguration : IEntityTypeConfiguration<MfaConfiguration>
{
    public void Configure(EntityTypeBuilder<MfaConfiguration> builder)
    {
        builder.ToTable("mfa_configurations");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");

        builder.Property(m => m.UserId)
            .HasConversion(id => id.Value, value => UserId.From(value))
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(m => m.MfaType)
            .HasConversion<string>()
            .HasColumnName("mfa_type")
            .IsRequired();

        builder.Property(m => m.SecretKey)
            .HasColumnName("secret_key")
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(m => m.IsPrimary)
            .HasColumnName("is_primary")
            .IsRequired();

        builder.Property(m => m.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
    }
}
