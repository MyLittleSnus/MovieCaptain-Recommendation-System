namespace MovieCaptain.Content.API.Models;

public class MovieRatingResponse
{
	public Guid Id { get; init; }
	public string Content { get; init; }
	public AuthorResponse Author { get; init; }
	public int Stars { get; init; }
	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}