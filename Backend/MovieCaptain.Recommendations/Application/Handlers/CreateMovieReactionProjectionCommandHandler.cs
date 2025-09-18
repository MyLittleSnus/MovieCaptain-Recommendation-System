using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Application.Exceptions;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class CreateMovieReactionProjectionCommandHandler : IRequestHandler<CreateMovieReactionProjectionCommand>
{
	private readonly RecommendationsDbContext _context;

	public CreateMovieReactionProjectionCommandHandler(RecommendationsDbContext context)
	{
		_context = context;
	}

	public async Task Handle(CreateMovieReactionProjectionCommand command, CancellationToken cancellationToken)
	{
		Viewer viewer = await _context.Viewers.Include(v => v.Ratings)
			.FirstOrDefaultAsync(
				predicate: v => v.Id == command.ViewerId,
				cancellationToken: cancellationToken) ?? throw new ViewerNotFoundException(command.ViewerId);

		viewer.Ratings?.Add(new MovieRating
		{
			MovieId = command.MovieId,
			Stars = command.Stars,
		});

		_context.Update(viewer);

		await _context.SaveChangesAsync(cancellationToken);
	}
}