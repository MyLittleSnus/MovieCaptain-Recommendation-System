namespace MovieCaptain.Recommendations.API.Models;

public class MovieResponse
{
	public Guid Id { get; init; }

	public string Title { get; init; } = string.Empty;

	public string Description { get; init; } = string.Empty;

	public string Country { get; init; } = string.Empty;

	public DateOnly Released { get; init; } = default;
}

public class RecommendedMovieResponse
{
	public MovieResponse Movie { get; init; }
	public decimal Similarity { get; init; }
}