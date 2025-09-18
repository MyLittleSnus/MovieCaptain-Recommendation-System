using MediatR;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Reactions.Commands;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Reactions.Handlers;

public class LeaveReviewCommentReactionCommandHandler
	: LeaveReactionCommandHandler<Commentary, CommentReaction>,
		IRequestHandler<LeaveLikeReactionCommand<Commentary, CommentReaction>, Reaction>,
		IRequestHandler<LeaveDislikeReactionCommand<Commentary, CommentReaction>, Reaction>,
		IRequestHandler<LeaveFunnyReactionCommand<Commentary, CommentReaction>, Reaction>
{
	public LeaveReviewCommentReactionCommandHandler(ContentDbContext context, ExecutionContextAccessor executionContextAccessor)
		: base(context, executionContextAccessor)
	{

	}

	protected override Reaction MapReaction(Reaction reaction, Commentary target)
	{
		return new CommentReaction(reaction, target.Id);
	}

	public Task<Reaction> Handle(LeaveLikeReactionCommand<Commentary, CommentReaction> request, CancellationToken cancellationToken)
	{
		return base.Handle(request, cancellationToken);
	}

	public Task<Reaction> Handle(LeaveDislikeReactionCommand<Commentary, CommentReaction> request, CancellationToken cancellationToken)
	{
		return base.Handle(request, cancellationToken);
	}

	public Task<Reaction> Handle(LeaveFunnyReactionCommand<Commentary, CommentReaction> request, CancellationToken cancellationToken)
	{
		return base.Handle(request, cancellationToken);
	}
}