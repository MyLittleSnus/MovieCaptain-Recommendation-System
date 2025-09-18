using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Common.Services;
using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Application.Exceptions;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class RemoveMoviePreferenceCommandHandler : IRequestHandler<RemoveMoviePreferenceCommand>
{
	private readonly RecommendationsDbContext _context;
	private readonly ExecutionContext? _executionContext;

	public RemoveMoviePreferenceCommandHandler(RecommendationsDbContext context, ExecutionContextAccessor contextAccessor)
	{
		_context = context;
		_executionContext = contextAccessor.Get();
	}

	public async Task Handle(RemoveMoviePreferenceCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Viewer viewer = await _context.Viewers.Include(viewer => viewer.Preferences)
				.FirstOrDefaultAsync(
				predicate: v => v.Id == identityId,
				cancellationToken: cancellationToken)
			?? throw new ViewerNotFoundException(identityId);

		Movie preferenceToRemove = viewer.Preferences?.FirstOrDefault(p => p.Id == request.MovieId)
			?? throw new InvalidOperationException($"Preference {request.MovieId} not being referenced by viewer {viewer.FullName}");
		viewer.Preferences?.Remove(preferenceToRemove);

		_context.Update(viewer);

		await _context.SaveChangesAsync(cancellationToken);
	}
}