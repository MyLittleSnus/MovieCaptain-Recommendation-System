using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using MovieCaptain.Common.Services;

using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Reactions.Commands;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Reactions;
using MovieCaptain.Content.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Reactions.Handlers;

public abstract class LeaveReactionCommandHandler<TReactionTarget, TReactionType>
	where TReactionTarget : class, IReactionTarget<TReactionType>
	where TReactionType : Reaction, ITargetReaction<TReactionTarget>
{
	private readonly ContentDbContext _context;
	private readonly ExecutionContext? _executionContext;

	protected LeaveReactionCommandHandler(ContentDbContext context, ExecutionContextAccessor executionContextAccessor)
	{
		_context = context;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<Reaction> Handle(LeaveReactionCommand<TReactionTarget, TReactionType> request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author = await _context.Authors.Include(a => a.Reactions)
				.FirstOrDefaultAsync(a => a.Id == identityId, cancellationToken: cancellationToken)
			?? throw new AuthorNotFoundException(identityId);
		TReactionTarget target = await _context.Set<TReactionTarget>()
				.FirstOrDefaultAsync(c => c.Id == request.TargetId, cancellationToken: cancellationToken)
			?? throw new CommentNotFoundException(request.TargetId);
		TReactionType? existingReaction = author.Reactions?.OfType<TReactionType>().FirstOrDefault(r => r.TargetId == request.TargetId);
		if (existingReaction is not null)
		{
			TReactionType? toRemove = target.Reactions?.OfType<TReactionType>().FirstOrDefault(r => r.Id == existingReaction.TargetId);
			if (toRemove is not null)
			{
				target.Reactions?.Remove(toRemove);
			}
		}
		Reaction reaction = Reaction.Create(request.Reaction, author);

		EntityEntry<Reaction> added = _context.Set<Reaction>().Add(MapReaction(reaction, target));
		await _context.SaveChangesAsync(cancellationToken);

		return added.Entity;
	}

	protected abstract Reaction MapReaction(Reaction reaction, TReactionTarget target);
}