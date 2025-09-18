using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;
using MovieCaptain.Recommendations.Infrastructure.Utils;

namespace MovieCaptain.Recommendations.Infrastructure.Algorithms;

public record MovieRecommendationMetadata(double Score, bool IsUkrainian);

public class CosineRecommendationSystem : IContentBasedRecommendationSystem
{
	private double[] BuildUserVector(Viewer viewer, List<Movie> library, int vectorSize)
	{
		double[] userVector = new double[vectorSize];
		userVector[^2] = 1.0; // Recency
		if (viewer.Preferences is null || viewer.Preferences.Count == 0)
		{
			// library average popularity for cold-start
			double avgLibraryPopularity = library.Any()
				? library.Average(m => m.Reactions)
				: 1;

			userVector[^1] = Math.Log(1 + avgLibraryPopularity); //  Popularity, scaled

			return userVector;
		}

		foreach (Movie movie in viewer.Preferences)
		{
			for (int i = 0; i < vectorSize; i++)
			{
				userVector[i] += movie.Vector[i];
			}
		}

		// preference average for starts when preference list is not empty
		double avgPopularity = viewer.Preferences.Average(m => m.Reactions);

		userVector[^1] = Math.Log(1 + avgPopularity);

		for (int i = 0; i < vectorSize - 2; i++)
		{
			userVector[i] /= viewer.Preferences.Count;
		}

		return userVector;
	}

	public Dictionary<Guid, MovieRecommendationMetadata> GetRelevant(Viewer viewer, List<Movie> library)
	{
		int vectorSize = library.FirstOrDefault()?.Vector.Length ?? 2;
		double[] userVector = BuildUserVector(viewer, library, vectorSize);

		HashSet<Guid> seen = viewer.Preferences?.Select(m => m.Id).ToHashSet() ?? [];
		List<Movie> candidates = library
			.Where(m => !seen.Contains(m.Id))
			.ToList();

		Dictionary<Guid, MovieRecommendationMetadata> scores = candidates.ToDictionary(
			movie => movie.Id,
			movie => new MovieRecommendationMetadata(
				Score: OptimizedCosineSimilarity(userVector, movie.Vector),
				IsUkrainian: movie.IsUkrainian));

		IEnumerable<MovieRecommendationMetadata> nonZeroScores = scores.Values.Where(v => v.Score > 0).ToList();
		double medium = nonZeroScores.Any() ? nonZeroScores.Average(m => m.Score) : 1;

		return scores
			.Where(kv => kv.Value.Score >= medium)
			.OrderByDescending(kv => kv.Value.Score)
			.ThenBy(kv => kv.Value.IsUkrainian)
			.ToDictionary(kv => kv.Key, kv => kv.Value);
	}

	public static double OptimizedCosineSimilarity(double[] userVector, double[] movieVector)
	{
		List<double> u = [];
		List<double> m = [];

		for (int i = 0; i < userVector.Length; i++)
		{
			if (userVector[i] == 0.0 && movieVector[i] == 0.0)
				continue;

			u.Add(userVector[i]);
			m.Add(movieVector[i]);
		}

		double similarity = VectorUtils.CosineSimilarity(u.ToArray(), m.ToArray());

		return similarity;
	}
}