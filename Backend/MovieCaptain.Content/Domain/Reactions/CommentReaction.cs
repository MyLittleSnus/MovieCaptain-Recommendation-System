using MovieCaptain.Content.Domain.Commentaries;

namespace MovieCaptain.Content.Domain.Reactions;

public class CommentReaction : Reaction, ITargetReaction<Commentary>
{
	private CommentReaction() { }

	public CommentReaction(Reaction reaction, Guid commentaryId)
	{
		Id = reaction.Id;
		Name = reaction.Name;
		Author = reaction.Author;
		AuthorId = reaction.AuthorId;
		TargetId = commentaryId;
	}

	public Guid TargetId { get; init; }

	public Commentary Target { get; init; }
}

public interface ITargetReaction<TTarget>
{
	public Guid TargetId { get; init; }
	public TTarget Target { get; init; }
}