namespace MovieCaptain.Recommendations.Infrastructure.Utils;

public static class VectorUtils
{
	public static double CosineSimilarity(double[] userVector, double[] filmVector)
	{
		if (userVector.Length != filmVector.Length)
			throw new ArgumentException("Vectors must be of same length.");

		double dot = 0;
		double magA = 0;
		double magB = 0;

		for (int i = 0; i < userVector.Length; i++)
		{
			dot += userVector[i] * filmVector[i];
			magA += userVector[i] * userVector[i];
			magB += filmVector[i] * filmVector[i];
		}
		double denominator = Math.Sqrt(magA) * Math.Sqrt(magB);

		return denominator == 0 ? 0 : dot / denominator;
	}
}