using IamService.Domain.Aggregates.Consent;
using IamService.Domain.Aggregates.User;

namespace IamService.Application.Common.Interfaces;

public interface IConsentRepository
{
    Task AddAsync(Consent consent, CancellationToken cancellationToken = default);
    Task<Consent?> FindByIdAsync(ConsentId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Consent>> FindActiveByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Consent consent, CancellationToken cancellationToken = default);
}
