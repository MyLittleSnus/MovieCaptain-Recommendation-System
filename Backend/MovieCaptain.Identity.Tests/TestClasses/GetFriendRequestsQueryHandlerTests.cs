using System.Security.Claims;

using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using MovieCaptain.Identity.Application.Handlers;
using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Infrastructure.Persistence;
using MovieCaptain.Common.Services;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Identity.Tests;

public class GetFriendRequestsQueryHandlerTests
{
    private readonly ParticipantsContext _context;
    private readonly ExecutionContextAccessor _executionContextAccessor;
    private readonly Guid _currentUserId;

    public GetFriendRequestsQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ParticipantsContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ParticipantsContext(options, null!);

        _currentUserId = Guid.NewGuid();

        // Mock the ExecutionContextStore
        Mock<ExecutionContextStore> executionContextStoreMock = new();
        // Setup the ExecutionContext store to return a valid ExecutionContext
        executionContextStoreMock
            .Setup(store => store.Get())
            .Returns(new ExecutionContext(
                _currentUserId,
                new ClaimsPrincipal(
                    new ClaimsIdentity([
                        new Claim(ClaimTypes.NameIdentifier, _currentUserId.ToString()),
                        new Claim(ClaimTypes.Email, "testuser@test.com"),
                        new Claim(ClaimTypes.Name, "testuser@test.com"),
                        new Claim(ClaimTypes.SerialNumber, Guid.NewGuid().ToString())
                    ])))
            );

        _executionContextAccessor = new ExecutionContextAccessor(executionContextStoreMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnMatchingFriendRequests()
    {
        // Arrange
        var recipientId = Guid.NewGuid();

        var friendRequest = new FriendRequest
        {
            Id = Guid.NewGuid(),
            FromId = _currentUserId,
            ToId = recipientId
        };

        _context.FriendRequests.Add(friendRequest);
        await _context.SaveChangesAsync();

        var handler = new GetFriendRequestsQueryHandler(_context, _executionContextAccessor);
        var query = new GetFriendRequestsQuery(recipientId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        var requestList = Assert.IsAssignableFrom<IEnumerable<FriendRequest>>(result);
        Assert.Single(requestList);
        Assert.Equal(friendRequest.Id, ((FriendRequest)requestList.First()).Id);
    }

    [Fact]
    public async Task Handle_ShouldReturnEmpty_WhenNoMatchingRequests()
    {
        // Arrange
        var recipientId = Guid.NewGuid();

        _context.FriendRequests.Add(new FriendRequest
        {
            Id = Guid.NewGuid(),
            FromId = Guid.NewGuid(), // not current user
            ToId = recipientId
        });

        await _context.SaveChangesAsync();

        var handler = new GetFriendRequestsQueryHandler(_context, _executionContextAccessor);
        var query = new GetFriendRequestsQuery(recipientId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenUnauthorized()
    {
        // Arrange
        var unauthorizedAccessor = new ExecutionContextAccessor(
            Moq.Mock.Of<ExecutionContextStore>(s => s.Get() == null));

        var handler = new GetFriendRequestsQueryHandler(_context, unauthorizedAccessor);
        var query = new GetFriendRequestsQuery(Guid.NewGuid());

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(query, CancellationToken.None));
    }
}