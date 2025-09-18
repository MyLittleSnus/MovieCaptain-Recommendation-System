using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;

public interface IContentBasedRecommendationSystem
{
	Dictionary<Guid, MovieRecommendationMetadata> GetRelevant(Viewer viewer, List<Movie> library);
}