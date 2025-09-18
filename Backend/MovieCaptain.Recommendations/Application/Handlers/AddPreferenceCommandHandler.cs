using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCaptain.Common.Services;
using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Application.Exceptions;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class AddPreferenceCommandHandler : IRequestHandler<AddMoviePreferenceCommand>
{
	private readonly RecommendationsDbContext _context;
	private readonly ILogger<AddPreferenceCommandHandler> _logger;
	private readonly ExecutionContext? _executionContext;

	public AddPreferenceCommandHandler(
		RecommendationsDbContext context,
		ILogger<AddPreferenceCommandHandler> logger,
		ExecutionContextAccessor contextAccessor)
	{
		_context = context;
		_logger = logger;
		_executionContext = contextAccessor.Get();
	}

	public async Task Handle(AddMoviePreferenceCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Viewer viewer = await _context.Viewers.Include(v => v.Preferences)
			.FirstOrDefaultAsync(
				predicate: v => v.Id == identityId,
				cancellationToken: cancellationToken)
			?? throw new ViewerNotFoundException(identityId);
		Movie movie = await _context.Movies
			.FirstOrDefaultAsync(
				predicate: m => m.Id == request.MovieId,
				cancellationToken: cancellationToken)
			?? throw new MovieNotFoundException(request.MovieId);

		if (viewer.Preferences?.Any(p => p.Id == movie.Id) ?? false)
		{
			throw new InvalidOperationException($"Viewer {viewer.FullName} already has a preference for {movie.Title}");
		}
		viewer.Preferences?.Add(movie);

		_context.UpdateRange(viewer, movie);

		_logger.LogInformation("Viewer {ViewerName} has added a preference movie {MovieName}", viewer.FullName, movie.Title);

		await _context.SaveChangesAsync(cancellationToken);
	}
}