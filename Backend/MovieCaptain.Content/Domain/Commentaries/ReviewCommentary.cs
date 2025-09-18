namespace MovieCaptain.Content.Domain.Commentaries;

public class ReviewCommentary : Commentary
{
	public ReviewCommentary():base() { }

	public Guid ReviewId { get; init; }
	public Review Review { get; init; }
}