using MovieCaptain.Common.Models;

namespace MovieCaptain.Content.Exchange.Messages;

public class MovieReactionAddedMessage(Guid movieId, int stars, Guid authorId) : ModuleExchangeMessage
{
	public Guid MovieId { get; } = movieId;
	public int Stars { get; } = stars;
	public Guid AuthorId { get; } = authorId;
}