namespace MovieCaptain.Recommendations.Domain;

public class MovieRating
{
	public Guid Id { get; init; }

	public Guid ViewerId { get; init; }
	public Viewer Viewer { get; init; }

	public Guid MovieId { get; init; }
	public int Stars { get; init; }
}