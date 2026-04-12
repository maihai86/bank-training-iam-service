using IamService.Domain.Aggregates.Consent;
using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IamService.Infrastructure.Persistence.EfCore.Configurations;

public sealed class ConsentConfiguration : IEntityTypeConfiguration<Consent>
{
    public void Configure(EntityTypeBuilder<Consent> builder)
    {
        builder.ToTable("consents");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasConversion(id => id.Value, value => ConsentId.From(value))
            .HasColumnName("id");

        builder.Property(c => c.UserId)
            .HasConversion(id => id.Value, value => UserId.From(value))
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(c => c.ClientId).HasColumnName("client_id").HasMaxLength(255).IsRequired();
        builder.Property(c => c.GrantedAt).HasColumnName("granted_at").IsRequired();
        builder.Property(c => c.ExpiresAt).HasColumnName("expires_at").IsRequired();
        builder.Property(c => c.RevokedAt).HasColumnName("revoked_at");

        builder.Property(c => c.Version).HasColumnName("version").IsConcurrencyToken();

        // Store scopes as JSON array
        builder.Property<List<string>>("_scopes")
            .HasColumnName("scopes")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasIndex(c => c.UserId);

        builder.Ignore(c => c.DomainEvents);
        builder.Ignore(c => c.IsActive);
        builder.Ignore(c => c.Scopes);
    }
}
