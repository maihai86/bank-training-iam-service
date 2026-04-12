using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Session;
using MediatR;

namespace IamService.Application.Features.Authentication.Queries;

public sealed record GetSessionQuery(Guid SessionId) : IRequest<SessionDto?>;

public sealed record SessionDto(
    Guid SessionId,
    Guid UserId,
    string IpAddress,
    string? UserAgent,
    DateTime CreatedAt,
    DateTime ExpiresAt,
    bool IsActive);

public sealed class GetSessionQueryHandler : IRequestHandler<GetSessionQuery, SessionDto?>
{
    private readonly ISessionRepository _sessionRepository;

    public GetSessionQueryHandler(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task<SessionDto?> Handle(GetSessionQuery request, CancellationToken cancellationToken)
    {
        var session = await _sessionRepository.FindByIdAsync(
            SessionId.From(request.SessionId), cancellationToken);

        if (session is null) return null;

        return new SessionDto(
            session.Id.Value,
            session.UserId.Value,
            session.IpAddress,
            session.UserAgent,
            session.CreatedAt,
            session.ExpiresAt,
            session.IsActive);
    }
}
