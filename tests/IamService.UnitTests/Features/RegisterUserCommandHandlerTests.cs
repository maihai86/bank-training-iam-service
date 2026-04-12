using FluentAssertions;
using IamService.Application.Common.Interfaces;
using IamService.Application.Common.Models;
using IamService.Application.Features.Registration.Commands;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Exceptions;
using IamService.Domain.ValueObjects;
using NSubstitute;

namespace IamService.UnitTests.Features;

public sealed class RegisterUserCommandHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _tokenService = Substitute.For<ITokenService>();
        _eventPublisher = Substitute.For<IEventPublisher>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new RegisterUserCommandHandler(
            _userRepository, _tokenService, _eventPublisher, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsRegisterUserResponse()
    {
        // Arrange
        var command = new RegisterUserCommand("user@example.com", "+84901234567", "P@ssword1234!");
        _userRepository.ExistsByEmailAsync(Arg.Any<Email>()).Returns(false);
        _tokenService.IssueProvisionalTokenAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new TokenResponse("access-token", "refresh-token", 300));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().NotBeEmpty();
        result.AccessToken.Should().Be("access-token");
    }

    [Fact]
    public async Task Handle_WithDuplicateEmail_ThrowsUserAlreadyExistsException()
    {
        // Arrange
        var command = new RegisterUserCommand("user@example.com", "+84901234567", "P@ssword1234!");
        _userRepository.ExistsByEmailAsync(Arg.Any<Email>()).Returns(true);

        // Act & Assert
        await Assert.ThrowsAsync<UserAlreadyExistsException>(
            () => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithValidCommand_PublishesDomainEvents()
    {
        // Arrange
        var command = new RegisterUserCommand("user@example.com", "+84901234567", "P@ssword1234!");
        _userRepository.ExistsByEmailAsync(Arg.Any<Email>()).Returns(false);
        _tokenService.IssueProvisionalTokenAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new TokenResponse("access-token", "refresh-token", 300));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _eventPublisher.Received(1).PublishAsync(Arg.Any<IamService.Domain.Common.IDomainEvent>());
    }

    [Fact]
    public async Task Handle_WithValidCommand_CallsSaveChanges()
    {
        // Arrange
        var command = new RegisterUserCommand("user@example.com", "+84901234567", "P@ssword1234!");
        _userRepository.ExistsByEmailAsync(Arg.Any<Email>()).Returns(false);
        _tokenService.IssueProvisionalTokenAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns(new TokenResponse("access-token", "refresh-token", 300));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
