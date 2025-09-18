using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;

namespace MovieCaptain.Recommendations.Infrastructure.Algorithms;

public class CollaborativeRecommendationSystem : ICollaborativeRecommendationSystem
{
	private readonly IEnumerable<ICollaborativeRecommender> _recommenders;

	public CollaborativeRecommendationSystem(IEnumerable<ICollaborativeRecommender> recommenders)
	{
		_recommenders = recommenders;
	}

	public Dictionary<Guid, double> GetRelevant(Viewer viewer)
	{
		Dictionary<Guid, double> combinedScores = new();
		Dictionary<Guid, double> combinedWeights = new();

		foreach (ICollaborativeRecommender recommender in _recommenders)
		{
			Dictionary<Guid, double> scores = recommender.GetCollaborativeScore(viewer);
			double weight = recommender.Weight;

			foreach (KeyValuePair<Guid, double> kv in scores)
			{
				if (combinedScores.TryAdd(kv.Key, 0))
					combinedWeights[kv.Key] = 0;

				combinedScores[kv.Key] += kv.Value * weight;
				combinedWeights[kv.Key] += weight;
			}
		}

		Dictionary<Guid, double> weightedAverages = combinedScores
			.Where(kv => combinedWeights[kv.Key] > 0)
			.ToDictionary(kv => kv.Key, kv => kv.Value / combinedWeights[kv.Key]);

		return Normalize(weightedAverages)
			.OrderByDescending(kv => kv.Value)
			.ToDictionary(kv => kv.Key, kv => kv.Value);
	}

	private static Dictionary<Guid, double> Normalize(Dictionary<Guid, double> scores)
	{
		if (scores.Count == 0) return scores;

		double mean = scores.Values.Average();
		double std = Math.Sqrt(scores.Values.Average(v => Math.Pow(v - mean, 2)));
		if (std < 1e-6) return scores.ToDictionary(kv => kv.Key, _ => 1.0);

		return scores.ToDictionary(
			kv => kv.Key,
			kv =>
			{
				double z = (kv.Value - mean) / std;
				return 1 / (1 + Math.Exp(-z));
			}
		);
	}
}