namespace MovieCaptain.Content.API.Models;

public class CreateMovieCommentaryRequest
{
	public string Content { get; init; } = string.Empty;
	public int Stars { get; init; }
}