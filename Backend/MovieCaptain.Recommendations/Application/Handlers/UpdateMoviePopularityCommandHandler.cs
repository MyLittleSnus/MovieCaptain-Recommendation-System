using MediatR;
using Microsoft.EntityFrameworkCore;

using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Application.Exceptions;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class UpdateMoviePopularityCommandHandler : IRequestHandler<UpdateMoviePopularityCommand>
{
	private readonly RecommendationsDbContext _context;

	public UpdateMoviePopularityCommandHandler(RecommendationsDbContext context)
	{
		_context = context;
	}

	public async Task Handle(UpdateMoviePopularityCommand request, CancellationToken cancellationToken)
	{
		Movie movie = await _context.Movies
			.FirstOrDefaultAsync(
				predicate: m => m.Id == request.MovieId,
				cancellationToken: cancellationToken) ?? throw new MovieNotFoundException(request.MovieId);
		movie.Reactions += 1;
		movie.Vector[^1] = Math.Log(1 + movie.Reactions);

		_context.Update(movie);

		await _context.SaveChangesAsync(cancellationToken);
	}
}