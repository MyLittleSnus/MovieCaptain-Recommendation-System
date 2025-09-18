using System.Security.Claims;

using MassTransit;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using Moq;

using MovieCaptain.Common.Services;

using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Commands;
using MovieCaptain.Content.Application.Movies.Handlers;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Content.Infrastructure.Persistence;

using Xunit;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Tests.TestClasses;

[Collection(nameof(CreateMovieCommandHandlerTestClass))]
public class CreateMovieCommandHandlerTestClass
{
    private readonly ContentDbContext _context;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;
    private readonly Mock<ILogger<CreateMovieCommandHandler>> _loggerMock;
    private readonly CreateMovieCommandHandler _handler;
    private readonly ExecutionContextAccessor _accessor;
    private readonly Guid _userId = Guid.NewGuid();

    private class FailingDbContext : ContentDbContext
    {
        public FailingDbContext(DbContextOptions<ContentDbContext> options) : base(options) { }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            throw new DbUpdateException("Simulated failure");
        }
    }

    public CreateMovieCommandHandlerTestClass()
    {
        DbContextOptions<ContentDbContext> options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ContentDbContext(options);

        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _loggerMock = new Mock<ILogger<CreateMovieCommandHandler>>();

        Mock<ExecutionContextStore> executionContextStoreMock = new Mock<ExecutionContextStore>();
        executionContextStoreMock.Setup(e => e.Get()).Returns(new ExecutionContext(
            _userId,
            new ClaimsPrincipal(new ClaimsIdentity([
                new Claim(ClaimTypes.NameIdentifier, _userId.ToString())
            ]))
        ));

        _accessor = new ExecutionContextAccessor(executionContextStoreMock.Object);



        _handler = new CreateMovieCommandHandler(_context, _publishEndpointMock.Object, _accessor, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateMovie_AndPublishMessage()
    {
        await _context.Authors.AddAsync(new Author(_userId, "test user", "test surname", string.Empty));
        // Arrange
        Genre genre = new() { Name = "Action" };
        Tag tag = new Tag("Adventure");

        await _context.Genres.AddAsync(genre);
        await _context.Tags.AddAsync(tag);
        await _context.SaveChangesAsync();

        CreateMovieCommand command = new(
            title: "Test Movie",
            description: "Description",
            released: new DateOnly(2024, 1, 1),
            isUkrainian: true,
            actors: [ "Actor 1" ],
            genreIds: [ genre.Id ],
            tags: [ tag.Id],
            country: "Ukraine"
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Movie", result.Title);
        _publishEndpointMock.Verify(pe =>
            pe.Publish(It.IsAny<MovieContentCreatedMessage>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowConflictException_WhenTitleExists()
    {
        // Arrange
        DbContextOptions<ContentDbContext> options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB
            .Options;

        Mock<IPublishEndpoint> publishMock = new();
        Mock<ILogger<CreateMovieCommandHandler>> loggerMock = new();

        string duplicateTitle = "Duplicate Title";

        // Seed existing movie
        await using (ContentDbContext seedContext = new(options))
        {
            await seedContext.Authors.AddAsync(new Author(_userId, "test user", "test surname", string.Empty));
            await seedContext.SaveChangesAsync();
            await seedContext.Movies.AddAsync(new Movie
            {
                Title = duplicateTitle,
                Description = "Doesn't matter",
                Released = DateOnly.FromDateTime(DateTime.UtcNow),
                IsUkrainian = false,
                Country = "USA",                 // required
                Actors = new List<string>()     // required
            });
            await seedContext.SaveChangesAsync();
        }

        // Create handler with new context
        await using var testContext = new ContentDbContext(options);
        CreateMovieCommandHandler handler = new CreateMovieCommandHandler(testContext, publishMock.Object, _accessor, loggerMock.Object);

        CreateMovieCommand command = new CreateMovieCommand(
            title: duplicateTitle,
            description: "Any",
            released: DateOnly.FromDateTime(DateTime.Now),
            isUkrainian: false,
            actors: [],
            genreIds: [],
            tags: [],
            country: "USA"
        );

        // Act & Assert
        await Assert.ThrowsAsync<ContentConflictException>(() => handler.Handle(command, CancellationToken.None));
    }
}