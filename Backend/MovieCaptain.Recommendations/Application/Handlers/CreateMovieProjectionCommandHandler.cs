using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;
using MovieCaptain.Recommendations.Infrastructure.Utils;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class CreateMovieProjectionCommandHandler : IRequestHandler<CreateMovieProjectionCommand>
{
	private readonly RecommendationsDbContext _context;

	public CreateMovieProjectionCommandHandler(RecommendationsDbContext context)
	{
		_context = context;
	}

	public async Task Handle(CreateMovieProjectionCommand request, CancellationToken cancellationToken)
	{
		if (await _context.Movies.AnyAsync(m =>
			m.Id == request.MovieContent.MovieId ||
			EF.Functions.Like(m.Title, request.MovieContent.Name), cancellationToken: cancellationToken))
			throw new InvalidOperationException($"Movie {request.MovieContent.Name} already exists");
		_context.Movies.Add(
			new Movie(
				request.MovieContent,
				request.MovieContent.BuildVector()));

		await _context.SaveChangesAsync(cancellationToken);
	}
}