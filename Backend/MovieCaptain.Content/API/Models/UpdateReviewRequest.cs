namespace MovieCaptain.Content.API.Models;

public class UpdateReviewRequest
{
	public Guid Id { get; init; }
	public string Title { get; init; }
	public string Text { get; init; }
	public int Rating { get; init; }
}