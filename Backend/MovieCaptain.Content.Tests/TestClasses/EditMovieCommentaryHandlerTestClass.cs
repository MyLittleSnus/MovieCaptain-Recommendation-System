using System.Security.Claims;

using Microsoft.EntityFrameworkCore;

using Moq;

using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Ratings.Commands;
using MovieCaptain.Content.Application.Movies.Ratings.Handlers;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Infrastructure.Persistence;

using Xunit;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Tests;

public class EditMovieCommentaryCommandHandlerTestClass
{
    private readonly Guid _testIdentityId = Guid.NewGuid();
    private readonly ContentDbContext _dbContext;
    private readonly EditMovieCommentaryCommandHandler _handler;

    public EditMovieCommentaryCommandHandlerTestClass()
    {
        var options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ContentDbContext(options);

        var executionContextStoreMock = new Mock<ExecutionContextStore>();
        executionContextStoreMock
            .Setup(store => store.Get())
            .Returns(new ExecutionContext(
                _testIdentityId,
                new ClaimsPrincipal(
                    new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, _testIdentityId.ToString()),
                        new Claim(ClaimTypes.Email, "testuser@test.com"),
                        new Claim(ClaimTypes.Name, "testuser@test.com"),
                        new Claim(ClaimTypes.SerialNumber, Guid.NewGuid().ToString())
                    }))));

        var executionContextAccessor = new ExecutionContextAccessor(executionContextStoreMock.Object);

        _handler = new EditMovieCommentaryCommandHandler(_dbContext, executionContextAccessor);
    }

    [Fact]
    public async Task Handle_ShouldDeleteCommentary_WhenAuthorIsCorrect()
    {
        // Arrange
        var comment = new MovieCommentary
        {
            Id = Guid.NewGuid(),
            AuthorId = _testIdentityId,
            MovieId = Guid.NewGuid(),
            Stars = 5,
            Text = "Nice movie!"
        };

        await _dbContext.MovieCommentaries.AddAsync(comment);
        await _dbContext.SaveChangesAsync();

        var command = new EditMovieCommentaryCommand(comment.Id, "updated", 5);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(comment.Id, result.Id);
        Assert.Empty(_dbContext.MovieCommentaries.ToList());
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenNotAuthor()
    {
        // Arrange
        var otherUserId = Guid.NewGuid();
        var comment = new MovieCommentary
        {
            Id = Guid.NewGuid(),
            AuthorId = otherUserId,
            MovieId = Guid.NewGuid(),
            Stars = 4,
            Text = "Not your comment"
        };

        await _dbContext.MovieCommentaries.AddAsync(comment);
        await _dbContext.SaveChangesAsync();

        var command = new EditMovieCommentaryCommand(comment.Id, "update", 5);

        // Act & Assert
        await Assert.ThrowsAsync<ContentOwnershipViolationException>(() =>
            _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCommentNotFound()
    {
        // Arrange
        EditMovieCommentaryCommand command = new EditMovieCommentaryCommand(Guid.NewGuid(), "update", 5);

        // Act & Assert
        await Assert.ThrowsAsync<CommentNotFoundException>(() =>
            _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenExecutionContextIsNull()
    {
        // Arrange
        ContentDbContext dbContext = new ContentDbContext(
            new DbContextOptionsBuilder<ContentDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        Mock<ExecutionContextStore> executionContextStoreMock = new();
        executionContextStoreMock.Setup(store => store.Get()).Returns((ExecutionContext?)null);
        ExecutionContextAccessor accessor = new(executionContextStoreMock.Object);
        EditMovieCommentaryCommandHandler handler = new(dbContext, accessor);

        EditMovieCommentaryCommand command = new(Guid.NewGuid(), "updated", 5);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(command, CancellationToken.None));
    }
}