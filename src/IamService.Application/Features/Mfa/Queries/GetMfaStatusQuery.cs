using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.User;
using MediatR;

namespace IamService.Application.Features.Mfa.Queries;

public sealed record GetMfaStatusQuery(Guid UserId) : IRequest<MfaStatusDto>;

public sealed record MfaStatusDto(
    bool IsEnabled,
    IReadOnlyList<string> EnrolledTypes);

public sealed class GetMfaStatusQueryHandler : IRequestHandler<GetMfaStatusQuery, MfaStatusDto>
{
    private readonly IUserRepository _userRepository;

    public GetMfaStatusQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<MfaStatusDto> Handle(GetMfaStatusQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.FindByIdAsync(UserId.From(request.UserId), cancellationToken)
            ?? throw new KeyNotFoundException($"User {request.UserId} not found.");

        var enrolledTypes = user.MfaConfigurations
            .Select(m => m.MfaType.ToString())
            .ToList();

        return new MfaStatusDto(user.IsMfaEnabled, enrolledTypes);
    }
}
