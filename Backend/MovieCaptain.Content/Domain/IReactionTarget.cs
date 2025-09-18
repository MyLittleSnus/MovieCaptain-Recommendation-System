using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.Domain;

public interface IReactionTarget<TReactionType> where TReactionType : Reaction
{
	public Guid Id { get; }
	public ICollection<TReactionType>? Reactions { get; }
}