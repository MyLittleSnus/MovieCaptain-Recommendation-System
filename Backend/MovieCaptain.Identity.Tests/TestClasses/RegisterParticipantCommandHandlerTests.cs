using MassTransit;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

using Moq;

using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Application.Handlers;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Exchange.Messages;

using Xunit;

namespace MovieCaptain.Identity.Tests.TestClasses;

public class RegisterParticipantCommandHandlerTests
{
    private readonly Mock<UserManager<Participant>> _userManagerMock;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;
    private readonly RegisterParticipantCommandHandler _handler;

    public RegisterParticipantCommandHandlerTests()
    {
        Mock<IUserStore<Participant>> userStoreMock = new();
        _userManagerMock = new Mock<UserManager<Participant>>(
            userStoreMock.Object, null, null, null, null, null, null, null, null);

        Mock<IRoleStore<IdentityRole<Guid>>> roleStoreMock = new();
        List<IRoleValidator<IdentityRole<Guid>>> roleValidators = [new RoleValidator<IdentityRole<Guid>>()];
        RoleManager<IdentityRole<Guid>> roleManagerMock = new(
            roleStoreMock.Object,
            roleValidators,
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            new Mock<ILogger<RoleManager<IdentityRole<Guid>>>>().Object
        );

        _publishEndpointMock = new Mock<IPublishEndpoint>();
        Mock<ILogger<RegisterParticipantCommandHandler>> loggerMock = new();

        _handler = new RegisterParticipantCommandHandler(
            _userManagerMock.Object,
            _publishEndpointMock.Object,
            loggerMock.Object,
           roleManagerMock
        );
    }

    [Fact]
    public async Task Handle_ShouldCreateUser_AndPublishMessage_WhenSuccessful()
    {
        // Arrange
        RegisterParticipantCommand request = new("john@example.com", "StrongPassword123!", "John", "Doe");

        _userManagerMock.Setup(um => um.FindByEmailAsync(request.Email))
            .ReturnsAsync((Participant?)null);

        _userManagerMock.Setup(um => um.CreateAsync(It.IsAny<Participant>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        IdentityResult result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        _publishEndpointMock.Verify(pe => pe.Publish(
            It.Is<UserRegisteredMessage>(msg =>
                msg.Identity.Name == "John" && msg.Identity.LastName == "Doe"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenEmailAlreadyExists()
    {
        // Arrange
        RegisterParticipantCommand request = new RegisterParticipantCommand("existing@example.com", "Password!", "Test", "User");

        _userManagerMock.Setup(um => um.FindByEmailAsync(request.Email))
            .ReturnsAsync(new Participant { Email = request.Email });

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(request, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldReturnFailedResult_WhenUserCreationFails()
    {
        // Arrange
        RegisterParticipantCommand request = new RegisterParticipantCommand("jane@example.com", "WeakPass", "Jane", "Smith");

        _userManagerMock.Setup(um => um.FindByEmailAsync(request.Email))
            .ReturnsAsync((Participant?)null);

        IdentityResult failedResult = IdentityResult.Failed(new IdentityError { Description = "Password too weak" });

        _userManagerMock.Setup(um => um.CreateAsync(It.IsAny<Participant>(), request.Password))
            .ReturnsAsync(failedResult);

        // Act
        IdentityResult result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        _publishEndpointMock.Verify(pe => pe.Publish(It.IsAny<UserRegisteredMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}