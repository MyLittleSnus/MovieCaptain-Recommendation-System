using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;

public interface ICollaborativeRecommendationSystem
{
	public Dictionary<Guid, double> GetRelevant(Viewer viewer);
}