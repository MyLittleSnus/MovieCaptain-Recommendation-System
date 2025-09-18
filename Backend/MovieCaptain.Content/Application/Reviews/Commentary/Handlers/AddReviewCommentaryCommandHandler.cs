using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Reviews.Commentary.Commands;
using MovieCaptain.Content.Application.Reviews.Exceptions;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Reviews.Commentary.Handlers;

public class AddReviewCommentaryCommandHandler : IRequestHandler<AddReviewCommentaryCommand, ReviewCommentary>
{
	private readonly ContentDbContext _context;
	private readonly ExecutionContext? _executionContext;

	public AddReviewCommentaryCommandHandler(ContentDbContext context, ExecutionContextAccessor executionContextAccessor)
	{
		_context = context;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<ReviewCommentary> Handle(AddReviewCommentaryCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == identityId, cancellationToken: cancellationToken) ?? throw new AuthorNotFoundException(identityId);
		Review review = await _context.Reviews.FindAsync([ request.ReviewId ], cancellationToken: cancellationToken)
			?? throw new ReviewNotFoundException(request.ReviewId);
		EntityEntry<ReviewCommentary> added = _context.ReviewCommentaries.Add(new ReviewCommentary
		{
			AuthorId = identityId,
			Author = author,
			ReviewId = review.Id,
			Text = request.Content
		});

		await _context.SaveChangesAsync(cancellationToken);

		return added.Entity;
	}
}