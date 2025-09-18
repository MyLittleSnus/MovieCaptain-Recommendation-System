namespace MovieCaptain.Content.API.Models;

public class ReactionResponse
{
	public string Name { get; init; }
	public AuthorResponse Author { get; init; }

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}