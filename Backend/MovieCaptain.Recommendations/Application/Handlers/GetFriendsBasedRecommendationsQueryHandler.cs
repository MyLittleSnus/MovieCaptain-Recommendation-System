using System.Diagnostics.CodeAnalysis;
using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Common.Services;
using MovieCaptain.Recommendations.Application.Models;
using MovieCaptain.Recommendations.Application.Queries;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure;
using MovieCaptain.Recommendations.Infrastructure.Algorithms;
using MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;
using MovieCaptain.Recommendations.Infrastructure.Persistence;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class GetFriendsBasedRecommendationsQueryHandler : IRequestHandler<GetFriendsBasedRecommendationsQuery, IEnumerable<RecommendationOutput>>
{
	private readonly RecommendationsDbContext _context;
	private readonly ExecutionContext? _executionContext;

	public GetFriendsBasedRecommendationsQueryHandler(
		IEnumerable<ICollaborativeRecommender> recommenders,
		ExecutionContextAccessor contextAccessor,
		RecommendationsDbContext context)
	{
		_context = context;
		_executionContext = contextAccessor.Get();
	}

	[SuppressMessage("ReSharper.DPA", "DPA0000: DPA issues")]
	public async Task<IEnumerable<RecommendationOutput>> Handle(GetFriendsBasedRecommendationsQuery request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Viewer viewer = await _context.Viewers
				.Include(v => v.Ratings)
				.Include(v => v.Friends)
				.ThenInclude(f => f.Ratings)
				.FirstOrDefaultAsync(v => v.Id == identityId, cancellationToken: cancellationToken)
			?? throw new InvalidOperationException($"Viewer {identityId} not found");

		CollaborativeRecommendationSystem system = new([
			new CollaborativePreferencesRecommender(),
			new CollaborativeRatingRecommender()
		]);

		Dictionary<Guid, double> score = system.GetRelevant(viewer);
		IEnumerable<Guid> ids = score.Select(s => s.Key);
		List<Movie> movies = await _context.Movies
			.Where(m => ids.Contains(m.Id))
			.ToListAsync(cancellationToken: cancellationToken);

		return movies
			.Select(m => new RecommendationOutput(m, score[m.Id] * 100))
			.OrderByDescending(o => o.SimilarityRate);
	}
}