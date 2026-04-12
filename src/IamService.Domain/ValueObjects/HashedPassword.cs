using IamService.Domain.Common;

namespace IamService.Domain.ValueObjects;

public sealed record HashedPassword
{
    private const int WorkFactor = 12;

    public string Hash { get; }

    private HashedPassword(string hash)
    {
        Hash = hash;
    }

    public static HashedPassword FromPlainText(string plainText)
    {
        if (string.IsNullOrWhiteSpace(plainText))
            throw new ArgumentException("Password cannot be empty.", nameof(plainText));

        var hash = BCrypt.Net.BCrypt.HashPassword(plainText, WorkFactor);
        return new HashedPassword(hash);
    }

    public static HashedPassword FromHash(string existingHash)
    {
        if (string.IsNullOrWhiteSpace(existingHash))
            throw new ArgumentException("Hash cannot be empty.", nameof(existingHash));

        return new HashedPassword(existingHash);
    }

    public bool Verify(string plainText)
    {
        if (string.IsNullOrWhiteSpace(plainText)) return false;
        return BCrypt.Net.BCrypt.Verify(plainText, Hash);
    }

    public override string ToString() => "[REDACTED]";
}
