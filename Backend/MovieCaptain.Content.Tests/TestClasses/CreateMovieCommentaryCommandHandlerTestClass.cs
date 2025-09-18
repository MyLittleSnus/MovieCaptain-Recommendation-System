using System.Security.Claims;

using MassTransit;

using MediatR;

using Microsoft.EntityFrameworkCore;

using Moq;

using MovieCaptain.Common.Services;

using MovieCaptain.Content.Application.Movies.Exceptions;
using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Application.Movies.Ratings.Commands;
using MovieCaptain.Content.Application.Movies.Ratings.Handlers;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Content.Infrastructure.Persistence;

using Xunit;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Tests.TestClasses;

public class CreateMovieCommentaryCommandHandlerTestClass
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly ContentDbContext _context;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock = new();
    private readonly Mock<ISender> _senderMock = new();
    private readonly ExecutionContextAccessor _accessor;

    public CreateMovieCommentaryCommandHandlerTestClass()
    {
        DbContextOptions<ContentDbContext> options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ContentDbContext(options);

        Mock<ExecutionContextStore> executionContextStoreMock = new Mock<ExecutionContextStore>();
        executionContextStoreMock.Setup(e => e.Get()).Returns(new ExecutionContext(
            _userId,
            new ClaimsPrincipal(new ClaimsIdentity([
                new Claim(ClaimTypes.NameIdentifier, _userId.ToString())
            ]))
        ));

        _accessor = new ExecutionContextAccessor(executionContextStoreMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldAddCommentary_AndPublishMessage()
    {
        await _context.Authors.AddAsync(new Author(_userId, "test user", "test surname", string.Empty));
        // Arrange
        var movieId = Guid.NewGuid();
        var movie = new Movie { Id = movieId, Title = "Test Movie", Country = "USA", Actors = [ "Some actor" ] };

        await _context.Movies.AddAsync(movie);
        await _context.SaveChangesAsync();

        _senderMock.Setup(s => s.Send(It.IsAny<GetMovieQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(movie);

        var handler = new CreateMovieCommentaryCommandHandler(
            _context, _accessor, _senderMock.Object, _publishEndpointMock.Object);

        var command = new AddMovieCommentaryCommand(movieId, "Nice movie", 4);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(movieId, result.MovieId);
        Assert.Equal("Nice movie", result.Text);
        Assert.Equal(4, result.Stars);
        Assert.Equal(_userId, result.AuthorId);

        _publishEndpointMock.Verify(pe =>
            pe.Publish(It.Is<MovieReactionAddedMessage>(
                msg => msg.MovieId == movieId && msg.Stars == 4 && msg.AuthorId == _userId),
                It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowUnauthorized_WhenNoExecutionContext()
    {
        // Arrange
        var contextStoreMock = new Mock<ExecutionContextStore>();
        contextStoreMock.Setup(s => s.Get()).Returns((ExecutionContext?)null);

        var accessor = new ExecutionContextAccessor(contextStoreMock.Object);

        var handler = new CreateMovieCommentaryCommandHandler(
            _context, accessor, _senderMock.Object, _publishEndpointMock.Object);

        var command = new AddMovieCommentaryCommand(Guid.NewGuid(), "text", 3);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrowMovieNotFoundException_WhenMovieIsNull()
    {
        // Arrange
        await _context.Authors.AddAsync(new Author(_userId, "test user", "test surname", string.Empty));
        await _context.SaveChangesAsync();
        _senderMock.Setup(s => s.Send(It.IsAny<GetMovieQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie?)null);

        CreateMovieCommentaryCommandHandler handler = new(
            _context, _accessor, _senderMock.Object, _publishEndpointMock.Object);

        AddMovieCommentaryCommand command = new(Guid.NewGuid(), "text", 3);

        // Act & Assert
        await Assert.ThrowsAsync<MovieNotFoundException>(() =>
            handler.Handle(command, CancellationToken.None));
    }
}