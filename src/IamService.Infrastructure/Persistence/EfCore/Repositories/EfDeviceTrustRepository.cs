using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.DeviceTrust;
using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;

namespace IamService.Infrastructure.Persistence.EfCore.Repositories;

public sealed class EfDeviceTrustRepository : IDeviceTrustRepository
{
    private readonly IamDbContext _context;

    public EfDeviceTrustRepository(IamDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(DeviceTrust device, CancellationToken cancellationToken = default)
    {
        await _context.DeviceTrusts.AddAsync(device, cancellationToken);
    }

    public async Task<DeviceTrust?> FindByIdAsync(DeviceId id, CancellationToken cancellationToken = default)
    {
        return await _context.DeviceTrusts
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<DeviceTrust>> FindByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        return await _context.DeviceTrusts
            .Where(d => d.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<DeviceTrust?> FindByFingerprintAsync(UserId userId, string fingerprint, CancellationToken cancellationToken = default)
    {
        return await _context.DeviceTrusts
            .FirstOrDefaultAsync(d => d.UserId == userId && d.DeviceFingerprint == fingerprint, cancellationToken);
    }

    public async Task UpdateAsync(DeviceTrust device, CancellationToken cancellationToken = default)
    {
        _context.DeviceTrusts.Update(device);
        await Task.CompletedTask;
    }
}
