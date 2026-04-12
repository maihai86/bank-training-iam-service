using Dapper;
using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.User;
using Npgsql;

namespace IamService.Infrastructure.Persistence.Dapper;

public sealed class DapperSessionReadRepository
{
    private readonly string _connectionString;

    public DapperSessionReadRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<SessionReadModel>> GetActiveSessionsByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);

        const string sql = """
            SELECT id, user_id, device_id, ip_address, user_agent, created_at, expires_at
            FROM sessions
            WHERE user_id = @UserId
              AND revoked_at IS NULL
              AND expires_at > NOW()
            ORDER BY created_at DESC
            """;

        var results = await connection.QueryAsync<SessionReadModel>(
            new CommandDefinition(sql, new { UserId = userId },
                cancellationToken: cancellationToken));

        return results.ToList();
    }
}

public sealed record SessionReadModel(
    Guid Id,
    Guid UserId,
    string? DeviceId,
    string IpAddress,
    string? UserAgent,
    DateTime CreatedAt,
    DateTime ExpiresAt);
