using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;

namespace IamService.Infrastructure.Persistence.EfCore.Repositories;

public sealed class EfSessionRepository : ISessionRepository
{
    private readonly IamDbContext _context;

    public EfSessionRepository(IamDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Session session, CancellationToken cancellationToken = default)
    {
        await _context.Sessions.AddAsync(session, cancellationToken);
    }

    public async Task<Session?> FindByIdAsync(SessionId id, CancellationToken cancellationToken = default)
    {
        return await _context.Sessions
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Session>> FindActiveByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Sessions
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(Session session, CancellationToken cancellationToken = default)
    {
        _context.Sessions.Update(session);
        await Task.CompletedTask;
    }
}
