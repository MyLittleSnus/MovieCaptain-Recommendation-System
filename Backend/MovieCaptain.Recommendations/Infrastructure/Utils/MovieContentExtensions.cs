using MovieCaptain.Content.Exchange.Models;

namespace MovieCaptain.Recommendations.Infrastructure.Utils;

public static class MovieContentExtensions
{
	public static double[] BuildVector(this MovieContentDto dto)
	{
		int genreCount = dto.AllGenres.Count;
		int tagsCount = dto.AllTags.Count;
		double[] vector = new double[genreCount + tagsCount + 2];

		for (int i = 0; i < genreCount; i++)
		{
			vector[i] = dto.GenreIds.Contains(dto.AllGenres[i]) ? 1.0 : 0.0;
		}

		for (int i = 0; i < tagsCount; i++)
		{
			vector[genreCount + i] = dto.TagIds.Contains(dto.AllTags[i]) ? 1.0 : 0.0;
		}

		DateTime release = dto.ReleaseDate.ToDateTime(TimeOnly.MinValue);
		vector[^2] = release >= DateTime.UtcNow.AddDays(-120) ? 1.0 : 0.0;
		vector[^1] = Math.Log(1 + dto.Popularity);

		return vector;
	}
}