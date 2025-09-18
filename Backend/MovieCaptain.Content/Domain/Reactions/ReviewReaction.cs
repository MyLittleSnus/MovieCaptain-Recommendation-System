namespace MovieCaptain.Content.Domain.Reactions;

public class ReviewReaction : Reaction, ITargetReaction<Review>
{
	private ReviewReaction() { }

	public ReviewReaction(Reaction reaction, Guid reviewId)
	{
		Id = reaction.Id;
		Name = reaction.Name;
		Author = reaction.Author;
		AuthorId = reaction.AuthorId;
		TargetId = reviewId;
	}

	public Guid  TargetId { get; init; }
	public Review Target { get; init; }
}