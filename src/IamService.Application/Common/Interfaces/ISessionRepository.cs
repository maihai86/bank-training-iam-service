using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.User;

namespace IamService.Application.Common.Interfaces;

public interface ISessionRepository
{
    Task AddAsync(Session session, CancellationToken cancellationToken = default);
    Task<Session?> FindByIdAsync(SessionId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Session>> FindActiveByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Session session, CancellationToken cancellationToken = default);
}
