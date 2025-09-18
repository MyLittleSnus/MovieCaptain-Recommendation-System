using MediatR;

using MovieCaptain.Common.Services;

using MovieCaptain.Content.Application.Reactions.Commands;
using MovieCaptain.Content.Application.Reactions.Handlers;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Reactions;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Reviews.Reactions.Handlers;

public class LeaveReviewReactionCommandHandler :
	LeaveReactionCommandHandler<Review, ReviewReaction>,
	IRequestHandler<LeaveFunnyReactionCommand<Review, ReviewReaction>, Reaction>,
	IRequestHandler<LeaveLikeReactionCommand<Review, ReviewReaction>, Reaction>,
	IRequestHandler<LeaveDislikeReactionCommand<Review, ReviewReaction>, Reaction>
{
	public LeaveReviewReactionCommandHandler(
		ContentDbContext context,
		ExecutionContextAccessor executionContextAccessor)
		: base(context, executionContextAccessor) { }

	protected override Reaction MapReaction(Reaction reaction, Review target)
	{
		return new ReviewReaction(reaction, target.Id);
	}


	public Task<Reaction> Handle(LeaveLikeReactionCommand<Review, ReviewReaction> request, CancellationToken cancellationToken)
	{
		return base.Handle(request, cancellationToken);
	}

	public Task<Reaction> Handle(LeaveDislikeReactionCommand<Review, ReviewReaction> request, CancellationToken cancellationToken)
	{
		return base.Handle(request, cancellationToken);
	}

	public Task<Reaction> Handle(LeaveFunnyReactionCommand<Review, ReviewReaction> request, CancellationToken cancellationToken)
	{
		return base.Handle(request, cancellationToken);
	}
}