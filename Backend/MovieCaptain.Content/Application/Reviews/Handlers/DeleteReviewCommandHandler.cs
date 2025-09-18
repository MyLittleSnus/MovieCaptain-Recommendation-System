using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Reviews.Commands;
using MovieCaptain.Content.Application.Reviews.Exceptions;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Reviews.Handlers;

public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand>
{
	private readonly ExecutionContext? _executionContext;
	private readonly ContentDbContext _context;
	private readonly ILogger<DeleteReviewCommandHandler> _logger;

	public DeleteReviewCommandHandler(
		ContentDbContext context,
		ExecutionContextAccessor executionContextAccessor,
		ILogger<DeleteReviewCommandHandler> logger)
	{
		_context = context;
		_logger = logger;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author = await _context.Authors
			.FirstOrDefaultAsync(a => a.Id == identityId, cancellationToken: cancellationToken)
			?? throw new AuthorNotFoundException(identityId);

		Review review = await _context.Reviews
			.FirstOrDefaultAsync(r => r.Id == request.ReviewId, cancellationToken: cancellationToken)
			?? throw new ReviewNotFoundException(request.ReviewId);
		if (review.AuthorId != author.Id && author.HasAdminPrivilege is false)
			throw new ContentOwnershipViolationException();
		_context.Reviews.Remove(review);
		try
		{
			await _context.SaveChangesAsync(cancellationToken);
			_logger.LogInformation("Review {ReviewId} has been deleted by {AuthorName}", review.Id, author.FullName);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Review delete operation failed to execute");
		}
	}
}