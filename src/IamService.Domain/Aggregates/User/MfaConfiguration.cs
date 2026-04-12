using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.User;

public sealed class MfaConfiguration : Entity<Guid>
{
    public UserId UserId { get; private set; } = null!;
    public MfaType MfaType { get; private set; }
    public string SecretKey { get; private set; } = null!;
    public bool IsPrimary { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private MfaConfiguration() { }

    public static MfaConfiguration Create(UserId userId, MfaType mfaType, string secretKey, bool isPrimary = true)
    {
        return new MfaConfiguration
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            MfaType = mfaType,
            SecretKey = secretKey,
            IsPrimary = isPrimary,
            CreatedAt = DateTime.UtcNow
        };
    }
}
