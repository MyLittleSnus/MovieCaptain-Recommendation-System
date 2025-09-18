using MassTransit;
using Microsoft.EntityFrameworkCore;

using MovieCaptain.Content.Exchange.Messages;

using MovieCaptain.Recommendations.Application.Exceptions;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

namespace MovieCaptain.Recommendations.Infrastructure.Consumers;

public class MovieContentDeletedMessageConsumer : IConsumer<MovieContentDeletedMessage>
{
	private readonly RecommendationsDbContext _dbContext;

	public MovieContentDeletedMessageConsumer(RecommendationsDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task Consume(ConsumeContext<MovieContentDeletedMessage> context)
	{
		Movie movie = await _dbContext.Movies
			.FirstOrDefaultAsync(m => m.Id == context.Message.MovieId)
			?? throw new MovieNotFoundException(context.Message.MovieId);
		_dbContext.Movies.Remove(movie);

		await _dbContext.SaveChangesAsync();
	}
}