using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Common.Services;
using MovieCaptain.Recommendations.Application.Exceptions;
using MovieCaptain.Recommendations.Application.Queries;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class GetPersonalPreferencesCommandHandler : IRequestHandler<GetPersonalPreferencesCommand, IEnumerable<Movie>>
{
	private readonly RecommendationsDbContext _context;
	private readonly ExecutionContext? _executionContext;

	public GetPersonalPreferencesCommandHandler(RecommendationsDbContext context, ExecutionContextAccessor contextAccessor)
	{
		_context = context;
		_executionContext = contextAccessor.Get();
	}

	public async Task<IEnumerable<Movie>> Handle(GetPersonalPreferencesCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Viewer viewer = await _context.Viewers.Include(viewer => viewer.Preferences)
				.FirstOrDefaultAsync(v => v.Id == identityId, cancellationToken: cancellationToken)
			?? throw new ViewerNotFoundException(identityId);

		return viewer.Preferences ?? [];
	}
}