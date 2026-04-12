using Dapper;
using Npgsql;

namespace IamService.Infrastructure.Persistence.Dapper;

public sealed class DapperDeviceTrustReadRepository
{
    private readonly string _connectionString;

    public DapperDeviceTrustReadRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<DeviceTrustReadModel>> GetTrustedDevicesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);

        const string sql = """
            SELECT id, user_id, device_name, device_fingerprint, trusted_at
            FROM device_trusts
            WHERE user_id = @UserId
              AND revoked_at IS NULL
            ORDER BY trusted_at DESC
            """;

        var results = await connection.QueryAsync<DeviceTrustReadModel>(
            new CommandDefinition(sql, new { UserId = userId },
                cancellationToken: cancellationToken));

        return results.ToList();
    }
}

public sealed record DeviceTrustReadModel(
    Guid Id,
    Guid UserId,
    string DeviceName,
    string DeviceFingerprint,
    DateTime TrustedAt);
