using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Consent;
using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;

namespace IamService.Infrastructure.Persistence.EfCore.Repositories;

public sealed class EfConsentRepository : IConsentRepository
{
    private readonly IamDbContext _context;

    public EfConsentRepository(IamDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Consent consent, CancellationToken cancellationToken = default)
    {
        await _context.Consents.AddAsync(consent, cancellationToken);
    }

    public async Task<Consent?> FindByIdAsync(ConsentId id, CancellationToken cancellationToken = default)
    {
        return await _context.Consents
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Consent>> FindActiveByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Consents
            .Where(c => c.UserId == userId && c.RevokedAt == null && c.ExpiresAt > now)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(Consent consent, CancellationToken cancellationToken = default)
    {
        _context.Consents.Update(consent);
        await Task.CompletedTask;
    }
}
