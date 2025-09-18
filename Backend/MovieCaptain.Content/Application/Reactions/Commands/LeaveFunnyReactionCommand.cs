using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.Application.Reactions.Commands;

public class LeaveFunnyReactionCommand<TTarget, TReactionType>(Guid targetId)
	: LeaveReactionCommand<TTarget, TReactionType>(targetId, Domain.Reactions.Reaction.ReactionType.Funny)
	where TReactionType : Reaction
	where TTarget : class, IReactionTarget<TReactionType>;

public class LeaveLikeReactionCommand<TTarget, TReactionType>(Guid targetId)
	: LeaveReactionCommand<TTarget, TReactionType>(targetId, Domain.Reactions.Reaction.ReactionType.Like)
	where TReactionType : Reaction
	where TTarget : class, IReactionTarget<TReactionType>;

public class LeaveDislikeReactionCommand<TTarget, TReactionType>(Guid targetId)
	: LeaveReactionCommand<TTarget, TReactionType>(targetId, Domain.Reactions.Reaction.ReactionType.Dislike)
	where TReactionType : Reaction
	where TTarget : class, IReactionTarget<TReactionType>;