namespace MovieCaptain.Content.API.Models;

public record MovieResponse
{
	public Guid Id { get; init; }
	public string Title { get; init; } = string.Empty;
	public string Description { get; init; }
	public string Country { get; init; } = string.Empty;
	public List<string> Actors { get; init; } = [];
	public DateOnly ReleaseDate { get; init; }
	public List<string> Tags { get; init; } = [];
	public List<string> Genres { get; init; } = [];

	public List<MovieRatingResponse> Commentaries { get; init; } = [];
}