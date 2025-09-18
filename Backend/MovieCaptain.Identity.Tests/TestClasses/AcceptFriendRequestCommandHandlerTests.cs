using System.Security.Claims;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using MovieCaptain.Common.Services;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Application.Exceptions;
using MovieCaptain.Identity.Application.Handlers;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Infrastructure.Persistence;
using Xunit;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Identity.Tests.TestClasses;

public class AcceptFriendRequestCommandHandlerTests : IDisposable
{
    private readonly ParticipantsContext _context;
    private readonly AcceptFriendRequestCommandHandler _handler;
    private readonly Guid _testIdentityId;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;

    public AcceptFriendRequestCommandHandlerTests()
    {
        DbContextOptions<ParticipantsContext> options = new DbContextOptionsBuilder<ParticipantsContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ParticipantsContext(options, new Mock<IPublishEndpoint>().Object);

        _testIdentityId = Guid.NewGuid();

        var executionContextStoreMock = new Mock<ExecutionContextStore>();
        executionContextStoreMock.Setup(store => store.Get()).Returns(new ExecutionContext(
            _testIdentityId,
            new ClaimsPrincipal(
                new ClaimsIdentity([
                    new Claim(ClaimTypes.NameIdentifier, _testIdentityId.ToString()),
                    new Claim(ClaimTypes.Email, "testuser@test.com"),
                    new Claim(ClaimTypes.Name, "testuser@test.com"),
                    new Claim(ClaimTypes.SerialNumber, Guid.NewGuid().ToString())
                ])))
        );

        ExecutionContextAccessor executionContextAccessor = new(executionContextStoreMock.Object);
        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _handler = new AcceptFriendRequestCommandHandler(
            _context,
            executionContextAccessor,
            new Mock<ILogger<AcceptFriendRequestCommandHandler>>().Object,
            _publishEndpointMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldAddFriend_WhenRequestIsValid()
    {
        Guid requesterId = Guid.NewGuid();

        var identity = new Participant { Id = _testIdentityId, Friends = new List<Participant>() };
        var requester = new Participant { Id = requesterId };
        var friendRequest = new FriendRequest { Id = Guid.NewGuid(), ToId = _testIdentityId, From = requester };

        _context.Participants.Add(identity);
        _context.Participants.Add(requester);
        _context.FriendRequests.Add(friendRequest);
        await _context.SaveChangesAsync();

        var command = new AcceptFriendRequestCommand(friendRequest.Id);

        await _handler.Handle(command, CancellationToken.None);

        var updated = await _context.Participants.Include(p => p.Friends).FirstOrDefaultAsync(p => p.Id == _testIdentityId);
        Assert.Contains(updated.Friends, f => f.Id == requesterId);
        Assert.False(await _context.FriendRequests.AnyAsync(fr => fr.Id == friendRequest.Id));
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenUnauthorized()
    {
        var executionContextAccessor = new ExecutionContextAccessor(Mock.Of<ExecutionContextStore>(m =>
            m.Get() == null));

        var handler = new AcceptFriendRequestCommandHandler(
            _context,
            executionContextAccessor,
            new Mock<ILogger<AcceptFriendRequestCommandHandler>>().Object, _publishEndpointMock.Object);

        var command = new AcceptFriendRequestCommand(Guid.NewGuid());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenIdentityNotFound()
    {
        var command = new AcceptFriendRequestCommand(Guid.NewGuid());
        await Assert.ThrowsAsync<IdentityNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenFriendRequestNotFound()
    {
        var identity = new Participant { Id = _testIdentityId, Friends = new List<Participant>() };
        _context.Participants.Add(identity);
        await _context.SaveChangesAsync();

        var command = new AcceptFriendRequestCommand(Guid.NewGuid());
        await Assert.ThrowsAsync<FriendRequestNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenNotRequestRecipient()
    {
        var identity = new Participant { Id = _testIdentityId, Friends = new List<Participant>() };
        var anotherIdentityId = Guid.NewGuid();
        var friendRequest = new FriendRequest { Id = Guid.NewGuid(), ToId = anotherIdentityId, From = new Participant { Id = Guid.NewGuid() } };

        _context.Participants.Add(identity);
        _context.Participants.Add(friendRequest.From);
        _context.FriendRequests.Add(friendRequest);
        await _context.SaveChangesAsync();

        var command = new AcceptFriendRequestCommand(friendRequest.Id);
        await Assert.ThrowsAsync<FriendRequestNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}