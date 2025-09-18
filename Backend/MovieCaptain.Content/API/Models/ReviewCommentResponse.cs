namespace MovieCaptain.Content.API.Models;

public class ReviewCommentResponse
{
	public Guid Id { get; init; }
	public string Content { get; init; }
	public AuthorResponse Author { get; init; }
	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public List<ReactionResponse> Reactions { get; init; } = [];
}