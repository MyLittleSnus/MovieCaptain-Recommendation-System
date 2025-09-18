using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;
using MovieCaptain.Recommendations.Infrastructure.Utils;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class UpdateMovieProjectionCommandHandler : IRequestHandler<UpdateMovieProjectionCommand>
{
	private readonly RecommendationsDbContext _context;

	public UpdateMovieProjectionCommandHandler(RecommendationsDbContext context)
	{
		_context = context;
	}

	public async Task Handle(UpdateMovieProjectionCommand request, CancellationToken cancellationToken)
	{
		Movie movie = await _context.Movies
			.FirstOrDefaultAsync(m => m.Id == request.MovieContent.MovieId, cancellationToken: cancellationToken)
			?? throw new InvalidOperationException($"Movie {request.MovieContent.MovieId} not found");
		movie.Vector = request.MovieContent.BuildVector();

		movie.Title = request.MovieContent.Name;
		movie.Description = request.MovieContent.Description;
		movie.Country = request.MovieContent.Country;
		movie.Released = request.MovieContent.ReleaseDate;
		movie.IsUkrainian = request.MovieContent.IsUkrainian;

		_context.Update(movie);

		await _context.SaveChangesAsync(cancellationToken);
	}
}