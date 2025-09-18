using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Ratings.Commands;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Infrastructure.Persistence;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Movies.Ratings.Handlers;

public class EditMovieCommentaryCommandHandler : IRequestHandler<EditMovieCommentaryCommand, MovieCommentary>
{
	private readonly ContentDbContext _dbContext;
	private readonly ExecutionContext? _executionContext;

	public EditMovieCommentaryCommandHandler(ContentDbContext dbContext, ExecutionContextAccessor executionContextAccessor)
	{
		_dbContext = dbContext;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<MovieCommentary> Handle(EditMovieCommentaryCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		MovieCommentary comment = await _dbContext.MovieCommentaries
			.FirstOrDefaultAsync(
				predicate: mv => mv.Id == request.CommentId,
				cancellationToken: cancellationToken)
			?? throw new CommentNotFoundException(request.CommentId);

		if (comment.AuthorId != identityId) throw new ContentOwnershipViolationException();

		EntityEntry<MovieCommentary> deleted = _dbContext.Remove(comment);

		await _dbContext.SaveChangesAsync(cancellationToken);

		return deleted.Entity;
	}
}