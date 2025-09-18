namespace MovieCaptain.Content.API.Models;

public class ReviewResponse
{
	public Guid Id { get; init; }
	public MovieResponse Movie { get; init; }
	public string Title { get; set; }
	public string? Text { get; set; }
	public AuthorResponse Author { get; init; }
	public DateTime UpdatedAt { get; init; }
	public List<ReactionResponse> Reactions { get; init; } = [];
	public List<ReviewCommentResponse> Comments { get; init; } = [];
}