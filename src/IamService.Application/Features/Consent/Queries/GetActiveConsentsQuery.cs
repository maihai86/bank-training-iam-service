using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.User;
using MediatR;

namespace IamService.Application.Features.Consent.Queries;

public sealed record GetActiveConsentsQuery(Guid UserId) : IRequest<IReadOnlyList<ConsentDto>>;

public sealed record ConsentDto(
    Guid ConsentId,
    string ClientId,
    IReadOnlyList<string> Scopes,
    DateTime GrantedAt,
    DateTime ExpiresAt);

public sealed class GetActiveConsentsQueryHandler : IRequestHandler<GetActiveConsentsQuery, IReadOnlyList<ConsentDto>>
{
    private readonly IConsentRepository _consentRepository;

    public GetActiveConsentsQueryHandler(IConsentRepository consentRepository)
    {
        _consentRepository = consentRepository;
    }

    public async Task<IReadOnlyList<ConsentDto>> Handle(GetActiveConsentsQuery request, CancellationToken cancellationToken)
    {
        var consents = await _consentRepository.FindActiveByUserIdAsync(
            UserId.From(request.UserId), cancellationToken);

        return consents
            .Select(c => new ConsentDto(c.Id.Value, c.ClientId, c.Scopes, c.GrantedAt, c.ExpiresAt))
            .ToList();
    }
}
