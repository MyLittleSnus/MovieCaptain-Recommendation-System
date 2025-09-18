using Microsoft.EntityFrameworkCore;
using Moq;
using MovieCaptain.Identity.Application.Handlers;
using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Infrastructure.Persistence;
using MovieCaptain.Identity.Tests.Utils;
using Xunit;

namespace MovieCaptain.Identity.Tests;

[Collection(nameof(FindUserQueryHandlerTests))]
public class FindUserQueryHandlerTests
{

	[Fact]
	public async Task Handle_ShouldReturnParticipant_WhenMatchIsFound()
	{
		// Arrange
		DbContextOptions<ParticipantsContext> options = new DbContextOptionsBuilder<ParticipantsContext>()
			.UseInMemoryDatabase(databaseName: "FindUserDb")
			.Options;

		await using var context = new ParticipantsContext(options, null!);
		context.Participants.Add(new Participant
		{
			Name = "John",
			Surname = "Doe",
			Email = "john@example.com",
			UserName = "johnny"
		});
		await context.SaveChangesAsync();

		FindUserQueryHandler handler = new(context);
		Participant? result = await handler.Handle(new FindUserQuery("john"), CancellationToken.None);

		Assert.NotNull(result);
		Assert.Equal("john@example.com", result!.Email);
	}

	[Fact]
	public async Task Handle_ShouldReturnNull_WhenNoMatchIsFound()
	{
		// Arrange
		DbContextOptions<ParticipantsContext> options = new DbContextOptionsBuilder<ParticipantsContext>()
			.UseInMemoryDatabase(databaseName: "FindUserDb")
			.Options;

		await using ParticipantsContext context = new(options, null!);
		context.Participants.Add(new Participant
		{
			Name = "John",
			Surname = "Doe",
			Email = "john@example.com",
			UserName = "johnny"
		});
		await context.SaveChangesAsync();

		FindUserQuery query = new("no-match");
		FindUserQueryHandler handler = new(context);

		// Act
		Participant? result = await handler.Handle(query, CancellationToken.None);

		// Assert
		Assert.Null(result);
	}
}