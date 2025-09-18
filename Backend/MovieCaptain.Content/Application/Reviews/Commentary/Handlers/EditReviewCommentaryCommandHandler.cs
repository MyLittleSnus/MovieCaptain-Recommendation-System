using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Reviews.Commentary.Commands;
using MovieCaptain.Content.Application.Reviews.Commentary.Exceptions;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Reviews.Commentary.Handlers;

public class EditReviewCommentaryCommandHandler : IRequestHandler<EditReviewCommentaryCommand, ReviewCommentary>
{
	private readonly ContentDbContext _context;
	private readonly ExecutionContext? _executionContext;

	public EditReviewCommentaryCommandHandler(
		ContentDbContext context,
		ExecutionContextAccessor executionContextAccessor)
	{
		_context = context;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<ReviewCommentary> Handle(
		EditReviewCommentaryCommand request,
		CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author = await _context.Authors
			.FirstOrDefaultAsync(
				predicate: a => a.Id == identityId,
				cancellationToken: cancellationToken)
			?? throw new AuthorNotFoundException(identityId);
		ReviewCommentary reviewCommentary = await _context.ReviewCommentaries
			.FirstOrDefaultAsync(
				predicate: rc => rc.Id == request.ReviewCommentaryId,
				cancellationToken: cancellationToken)
			?? throw new ReviewCommentaryNotFoundException(request.ReviewCommentaryId);
		if (reviewCommentary.AuthorId != author.Id) throw new ContentOwnershipViolationException();
		reviewCommentary.Text = request.Content;

		EntityEntry<ReviewCommentary> updated = _context.Update(reviewCommentary);
		await _context.SaveChangesAsync(cancellationToken);

		return updated.Entity;
	}
}