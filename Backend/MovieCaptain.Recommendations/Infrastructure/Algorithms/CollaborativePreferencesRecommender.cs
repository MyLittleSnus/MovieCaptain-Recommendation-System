using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;

namespace MovieCaptain.Recommendations.Infrastructure.Algorithms;

public class CollaborativePreferencesRecommender : ICollaborativeRecommender
{
	private const int ConfidenceSmoothing = 1;

	public Dictionary<Guid, double> GetCollaborativeScore(Viewer viewer)
	{
		HashSet<Guid> userPrefs = viewer.Preferences?.Select(p => p.Id).ToHashSet() ?? [];

		Dictionary<Guid, double> scores = [];
		Dictionary<Guid, double> similaritySum = [];

		foreach (Viewer friend in viewer.Friends ?? Enumerable.Empty<Viewer>())
		{
			HashSet<Guid> friendPrefs = friend.Preferences?.Select(p => p.Id).ToHashSet() ?? [];
			List<Guid> common = userPrefs.Intersect(friendPrefs).ToList();
			int nCommon = common.Count;
			if (nCommon < 2) continue;

			double similarity = TryBinaryPearson(userPrefs, friendPrefs, common) ?? 0;
			if (similarity <= 0.3)
				similarity = TryJaccard(userPrefs, friendPrefs) ?? 0;

			if (similarity == 0) continue;

			double confidence = nCommon / (double)(userPrefs.Count + ConfidenceSmoothing);
			double weightedSimilarity = similarity * confidence;

			foreach (Guid movieId in friendPrefs.Where(movieId => !userPrefs.Contains(movieId)))
			{
				if (scores.TryAdd(movieId, 0))
					similaritySum[movieId] = 0;

				scores[movieId] += weightedSimilarity;
				similaritySum[movieId] += Math.Abs(weightedSimilarity);
			}
		}

		return scores
			.Where(kv => similaritySum[kv.Key] > 0)
			.ToDictionary(kv => kv.Key, kv => kv.Value / similaritySum[kv.Key]);
	}

	public double Weight => 0.3;

	private static double? TryBinaryPearson(HashSet<Guid> user, HashSet<Guid> friend, List<Guid> common)
	{
		double userMean = common.Select(id => user.Contains(id) ? 1 : 0).Average();
		double friendMean = common.Select(id => friend.Contains(id) ? 1 : 0).Average();

		double numerator = 0, denomA = 0, denomB = 0;

		foreach (Guid id in common)
		{
			double a = (user.Contains(id) ? 1 : 0) - userMean;
			double b = (friend.Contains(id) ? 1 : 0) - friendMean;
			numerator += a * b;
			denomA += a * a;
			denomB += b * b;
		}

		double denominator = Math.Sqrt(denomA * denomB);
		return denominator == 0 ? null : numerator / denominator;
	}

	private static double? TryJaccard(HashSet<Guid> user, HashSet<Guid> friend)
	{
		int intersection = user.Intersect(friend).Count();
		int union = user.Union(friend).Count();
		return union == 0 ? null : (double)intersection / union;
	}
}