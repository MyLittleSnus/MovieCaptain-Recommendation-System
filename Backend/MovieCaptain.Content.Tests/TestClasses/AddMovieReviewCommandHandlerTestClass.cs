using System.Security.Claims;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Moq;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Exceptions;
using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Application.Reviews.Commands;
using MovieCaptain.Content.Application.Reviews.Handlers;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Content.Infrastructure.Persistence;
using Xunit;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Tests.TestClasses;

public class AddMovieReviewCommandHandlerTestClass
{
    private readonly Guid _testUserId = Guid.NewGuid();
    private readonly ContentDbContext _dbContext;
    private readonly Mock<ISender> _senderMock = new();
    private readonly Mock<IPublishEndpoint> _publishEndpointMock = new();
    private readonly Mock<ILogger<AddMovieReviewCommandHandler>> _loggerMock = new();
    private readonly AddMovieReviewCommandHandler _handler;

    public AddMovieReviewCommandHandlerTestClass()
    {
        var options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new ContentDbContext(options);

        Mock<ExecutionContextStore> executionContextStoreMock = new Mock<ExecutionContextStore>();
        executionContextStoreMock
            .Setup(store => store.Get())
            .Returns(new ExecutionContext(
                _testUserId,
                new ClaimsPrincipal(
                    new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, _testUserId.ToString())
                    }))));

        var executionContextAccessor = new ExecutionContextAccessor(executionContextStoreMock.Object);

        _handler = new AddMovieReviewCommandHandler(_dbContext, _senderMock.Object, executionContextAccessor, _publishEndpointMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldThrowUnauthorizedAccess_WhenExecutionContextIsNull()
    {
        // Arrange
        DbContextOptions<ContentDbContext> dbContextOptions = new DbContextOptionsBuilder<ContentDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        await using ContentDbContext dbContext = new ContentDbContext(dbContextOptions);

        Mock<ISender> senderMock = new Mock<ISender>();
        Mock<ILogger<AddMovieReviewCommandHandler>> loggerMock = new Mock<ILogger<AddMovieReviewCommandHandler>>();
        Mock<IPublishEndpoint> publishEndpointMock = new Mock<IPublishEndpoint>();

        Mock<ExecutionContextStore> executionContextStoreMock = new Mock<ExecutionContextStore>();
        executionContextStoreMock.Setup(store => store.Get()).Returns((ExecutionContext)null);

        ExecutionContextAccessor executionContextAccessor = new ExecutionContextAccessor(executionContextStoreMock.Object);

        AddMovieReviewCommandHandler handler = new(
            dbContext,
            senderMock.Object,
            executionContextAccessor,
            publishEndpointMock.Object,
            loggerMock.Object);

        AddMovieReviewCommand command = new AddMovieReviewCommand(Guid.NewGuid(), "Test Title", "Test Text", 4);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(command, CancellationToken.None));
    }
    [Fact]
    public async Task Handle_ShouldThrowAuthorNotFound_WhenAuthorDoesNotExist()
    {
        // EntityEntry<Movie> addedMovie = _dbContext.Movies.Add(new Movie {  Title = "Test Movie", Actors = [], Country = "USA"});
        await _dbContext.SaveChangesAsync();

        AddMovieReviewCommand command = new(Guid.NewGuid(), "Test Title", "Test Text", 5);

        await Assert.ThrowsAsync<AuthorNotFoundException>(() =>
            _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrowMovieNotFound_WhenMovieNotFound()
    {
        _dbContext.Authors.Add(new Author(_testUserId, "test user", "test surname", string.Empty));
        await _dbContext.SaveChangesAsync();
        AddMovieReviewCommand command = new AddMovieReviewCommand(Guid.NewGuid(), "Review", "Some text", 3);

        _senderMock.Setup(s => s.Send(It.IsAny<GetMovieQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie?)null);

        await Assert.ThrowsAsync<MovieNotFoundException>(() =>
            _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldCreateReview_WhenValid()
    {
        var movieId = Guid.NewGuid();
        var command = new AddMovieReviewCommand(movieId, "Valid Review", "Nice one", 4);
        _dbContext.Authors.Add(new Author(_testUserId, "test user", "test surname", string.Empty));
        await _dbContext.SaveChangesAsync();
        var movie = new Movie { Id = movieId, Title = "Some Movie" };
        _senderMock.Setup(s => s.Send(It.IsAny<GetMovieQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(movie);

        Review review = await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(review);
        Assert.Equal(movieId, review.MovieId);
        Assert.Equal(_testUserId, review.AuthorId);
        Assert.Equal("Valid Review", review.Title);
        Assert.Equal(4, review.Rating);

        _publishEndpointMock.Verify(p => p.Publish(
            It.Is<MovieReactionAddedMessage>(m =>
                m.MovieId == movieId &&
                m.Stars == 4 &&
                m.AuthorId == _testUserId),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}