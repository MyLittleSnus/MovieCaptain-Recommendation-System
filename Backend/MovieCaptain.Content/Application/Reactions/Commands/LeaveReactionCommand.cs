using MediatR;
using MovieCaptain.Content.Application.Reactions.Handlers;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.Application.Reactions.Commands;

public abstract class LeaveReactionCommand<TTarget, TReactionType>(Guid targetId, Reaction.ReactionType reaction)
	: IRequest<Reaction> where TTarget : IReactionTarget<TReactionType>
where TReactionType : Reaction
{
	public Guid TargetId { get; } = targetId;
	public Reaction.ReactionType Reaction { get; } = reaction;
}