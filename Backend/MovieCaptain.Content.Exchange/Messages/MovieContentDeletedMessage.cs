namespace MovieCaptain.Content.Exchange.Messages;

public class MovieContentDeletedMessage(Guid movieId)
{
	public Guid MovieId { get; } = movieId;
}