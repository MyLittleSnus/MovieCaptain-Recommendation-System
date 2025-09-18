using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCaptain.Common.Services;

using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Ratings.Commands;
using MovieCaptain.Content.Application.Reviews.Exceptions;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Movies.Ratings.Handlers;

public class RemoveMovieCommentaryCommandHandler : IRequestHandler<RemoveMovieCommentaryCommand>
{
	private readonly ExecutionContext? _executionContext;
	private readonly ContentDbContext _context;
	private readonly ILogger<RemoveMovieCommentaryCommandHandler> _logger;

	public RemoveMovieCommentaryCommandHandler(
		ContentDbContext context,
		ExecutionContextAccessor executionContextAccessor,
		ILogger<RemoveMovieCommentaryCommandHandler> logger)
	{
		_context = context;
		_logger = logger;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task Handle(RemoveMovieCommentaryCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author = await _context.Authors
				.FirstOrDefaultAsync(a => a.Id == identityId, cancellationToken: cancellationToken)
			?? throw new AuthorNotFoundException(identityId);

		ReviewCommentary reviewComment = await _context.ReviewCommentaries
				.FirstOrDefaultAsync(r => r.Id == request.MovieCommentaryId, cancellationToken: cancellationToken)
			?? throw new ReviewNotFoundException(request.MovieCommentaryId);
		if (reviewComment.AuthorId != author.Id && author.HasAdminPrivilege is false)
			throw new ContentOwnershipViolationException();
		_context.ReviewCommentaries.Remove(reviewComment);
		try
		{
			await _context.SaveChangesAsync(cancellationToken);
			_logger.LogInformation("MovieCommentary {CommentId} has been deleted by {AuthorName}", reviewComment.Id, author.FullName);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "MovieCommentary delete operation failed to execute");
		}
	}
}