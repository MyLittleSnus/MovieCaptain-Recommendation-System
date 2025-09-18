using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCaptain.Common.Services;

using MovieCaptain.Recommendations.Application.Exceptions;
using MovieCaptain.Recommendations.Application.Models;
using MovieCaptain.Recommendations.Application.Queries;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Algorithms;
using MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class GetContentBasedRecommendationsQueryHandler : IRequestHandler<GetPersonalContentBasedRecommendationsQuery, IEnumerable<RecommendationOutput>>
{
	private readonly IContentBasedRecommendationSystem _contentBasedRecommendationSystem;
	private readonly ExecutionContext? _executionContext;
	private readonly RecommendationsDbContext _context;
	private readonly ILogger<GetContentBasedRecommendationsQueryHandler> _logger;

	public GetContentBasedRecommendationsQueryHandler(
		ExecutionContextAccessor contextAccessor, RecommendationsDbContext context, ILogger<GetContentBasedRecommendationsQueryHandler> logger)
	{
		_contentBasedRecommendationSystem = new CosineRecommendationSystem();
		_context = context;
		_logger = logger;
		_executionContext = contextAccessor.Get();
	}

	public async Task<IEnumerable<RecommendationOutput>> Handle(GetPersonalContentBasedRecommendationsQuery request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Viewer viewer = await _context.Viewers.Include(v => v.Preferences)
			.FirstOrDefaultAsync(
				predicate: v => v.Id == identityId,
				cancellationToken: cancellationToken) ?? throw new ViewerNotFoundException(identityId);
		List<Movie> library = await _context.Movies.ToListAsync(cancellationToken: cancellationToken);
		IEnumerable<KeyValuePair<Guid, MovieRecommendationMetadata>> contentBasedScores = _contentBasedRecommendationSystem.GetRelevant(viewer, library);
		List<Guid> moviePageIds = contentBasedScores
			.Skip(request.PageSize * request.PageNumber)
			.Take(request.PageSize)
			.Select(r => r.Key)
			.ToList();
		List<Movie> movies = library
			.Where(m => moviePageIds.Contains(m.Id))
			.ToList();

		return movies
			.Select(m =>
			{
				double similarityScore = contentBasedScores.FirstOrDefault(c => c.Key == m.Id).Value.Score;
				return new RecommendationOutput(m, similarityScore * 100);
			}).OrderByDescending(o => o.SimilarityRate);
	}
}