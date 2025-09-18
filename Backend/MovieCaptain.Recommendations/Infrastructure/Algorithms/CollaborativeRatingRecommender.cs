using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;

namespace MovieCaptain.Recommendations.Infrastructure.Algorithms;

public class CollaborativeRatingRecommender : ICollaborativeRecommender
{
	public double Weight => 0.7;

	private const int ConfidenceSmoothing = 1;

	public Dictionary<Guid, double> GetCollaborativeScore(Viewer viewer)
	{
		Dictionary<Guid, int> userRatings = viewer.Ratings?.ToDictionary(r => r.MovieId, r => r.Stars) ?? [];

		Dictionary<Guid, double> scores = [];
		Dictionary<Guid, double> similaritySum = [];

		foreach (Viewer friend in viewer.Friends?.Concat(viewer.Friends.SelectMany(f => f.Friends ?? [])) ?? [])
		{
			Dictionary<Guid, int> friendRatings = friend.Ratings?.ToDictionary(r => r.MovieId, r => r.Stars) ?? [];
			List<Guid> common = userRatings.Keys.Intersect(friendRatings.Keys).ToList();
			int nCommon = common.Count;
			if (nCommon < 2) continue;

			double similarity = TryPearson(userRatings, friendRatings, common) ?? 0;
			if (similarity <= 0.3)
				similarity = TrySpearman(userRatings, friendRatings, common) ?? 0;
			if (similarity <= 0.3)
				similarity = TryJaccard(userRatings.Keys.ToHashSet(), friendRatings.Keys.ToHashSet()) ?? 0;

			if (similarity == 0) continue;

			double confidence = nCommon / (double)(userRatings.Count + ConfidenceSmoothing);
			double weightedSimilarity = similarity * confidence;

			foreach (MovieRating rated in friend.Ratings ?? [])
			{
				if (userRatings.ContainsKey(rated.MovieId)) continue;

				if (scores.TryAdd(rated.MovieId, 0))
				{
					similaritySum[rated.MovieId] = 0;
				}

				scores[rated.MovieId] += weightedSimilarity * rated.Stars;
				similaritySum[rated.MovieId] += Math.Abs(weightedSimilarity);
			}
		}

		return scores
			.Where(kv => similaritySum[kv.Key] > 0)
			.ToDictionary(kv => kv.Key, kv => kv.Value / similaritySum[kv.Key]);
	}

	private static double? TryPearson(
		Dictionary<Guid, int> user,
		Dictionary<Guid, int> friend,
		List<Guid> common)
	{
		List<int> friendValues = common.Select(id => friend[id]).ToList();
		double friendMean = friendValues.Average();
		double userMean = common.Average(id => user[id]);

		double numerator = common.Sum(id => (user[id] - userMean) * (friend[id] - friendMean));
		double userDenominator = Math.Sqrt(common.Sum(id => Math.Pow(user[id] - userMean, 2)));
		double friendDenominator = Math.Sqrt(common.Sum(id => Math.Pow(friend[id] - friendMean, 2)));
		double denominator = userDenominator * friendDenominator;

		return denominator == 0 ? null : numerator / denominator;
	}

	private static double? TrySpearman(Dictionary<Guid, int> user, Dictionary<Guid, int> friend, List<Guid> common)
	{
		List<double> userRanks = Rank(common.Select(id => user[id]).ToList());
		List<double> friendRanks = Rank(common.Select(id => friend[id]).ToList());

		double userMean = userRanks.Average();
		double friendMean = friendRanks.Average();

		double numerator = 0, denomA = 0, denomB = 0;
		for (int i = 0; i < userRanks.Count; i++)
		{
			double a = userRanks[i] - userMean;
			double b = friendRanks[i] - friendMean;
			numerator += a * b;
			denomA += a * a;
			denomB += b * b;
		}

		double denominator = Math.Sqrt(denomA * denomB);

		return denominator == 0 ? null : numerator / denominator;
	}

	private static double? TryJaccard(HashSet<Guid> userMovies, HashSet<Guid> friendMovies)
	{
		int intersection = userMovies.Intersect(friendMovies).Count();
		int union = userMovies.Union(friendMovies).Count();

		return union == 0 ? null : (double)intersection / union;
	}

	private static List<double> Rank(List<int> values)
	{
		List<(int Value, int Index)> indexed = values
			.Select((v, i) => (Value: v, Index: i))
			.OrderBy(x => x.Value)
			.ToList();

		double[] ranks = new double[values.Count];
		int i = 0;

		while (i < indexed.Count)
		{
			int j = i;
			while (j < indexed.Count - 1 && indexed[j].Value == indexed[j + 1].Value)
				j++;

			double rank = (i + j + 2) / 2.0;

			for (int k = i; k <= j; k++)
				ranks[indexed[k].Index] = rank;

			i = j + 1;
		}

		return ranks.ToList();
	}
}