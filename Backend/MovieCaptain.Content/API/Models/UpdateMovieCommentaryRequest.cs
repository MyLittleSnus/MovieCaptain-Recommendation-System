namespace MovieCaptain.Content.API.Models;

public class UpdateMovieCommentaryRequest
{
	public string Content { get; init; } = string.Empty;
	public int Stars { get; init; }
}