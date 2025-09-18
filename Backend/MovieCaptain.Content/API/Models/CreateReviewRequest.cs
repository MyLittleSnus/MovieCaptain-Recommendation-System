namespace MovieCaptain.Content.API.Models;

public class CreateReviewRequest
{
	public int Rating { get; init; }
	public Guid MovieId { get; init; }
	public string Text { get; init; }
	public string Title { get; init; }
}