using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;

public interface ICollaborativeRecommender
{
	Dictionary<Guid, double> GetCollaborativeScore(Viewer viewer);
	public double Weight { get; }
}