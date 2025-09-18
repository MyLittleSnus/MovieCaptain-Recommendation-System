using MassTransit;
using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Commands;
using MovieCaptain.Content.Application.Movies.Exceptions;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Content.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Movies.Handlers;

public class DeleteMovieCommandHandler : IRequestHandler<DeleteMovieCommand, Movie>
{
	private readonly ContentDbContext _contentDbContext;
	private readonly ExecutionContext? _executionContext;
	private readonly ILogger<DeleteMovieCommandHandler> _logger;
	private readonly IPublishEndpoint _publishEndpoint;

	public DeleteMovieCommandHandler(
		ContentDbContext contentDbContext,
		ExecutionContextAccessor executionContextAccessor,
		ILogger<DeleteMovieCommandHandler> logger,
		IPublishEndpoint publishEndpoint)
	{
		_contentDbContext = contentDbContext;
		_logger = logger;
		_publishEndpoint = publishEndpoint;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<Movie> Handle(DeleteMovieCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author = await _contentDbContext.Authors.FirstOrDefaultAsync(a => a.Id == identityId, cancellationToken: cancellationToken)
			?? throw new AuthorNotFoundException(identityId);
		Movie movie = await _contentDbContext.Movies
				.Include(m => m.Commentaries)
				.Include(m => m.Reviews)
				.FirstOrDefaultAsync(
				predicate: m => m.Id == request.MovieId,
				cancellationToken: cancellationToken)
			?? throw new MovieNotFoundException(request.MovieId);

		bool hasRelatedContent = (movie.Commentaries?.Any() ?? false) || (movie.Reviews?.Any() ?? false);
		bool isPrivilegedAdmin = author.HasAdminPrivilege;

		if (hasRelatedContent && !isPrivilegedAdmin)
		{
			throw new InvalidOperationException("Cannot delete a movie with related content attached to it, contact an administrator with elevated privileges.");
		}

		if (movie.AuthorId != author.Id && !isPrivilegedAdmin)
		{
			throw new ContentOwnershipViolationException();
		}

		EntityEntry<Movie> deleted = _contentDbContext.Movies.Remove(movie);

		try
		{
			await _contentDbContext.SaveChangesAsync(cancellationToken);
			await _publishEndpoint.Publish(new MovieContentDeletedMessage(deleted.Entity.Id), cancellationToken);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to delete a movie {MovieName}", movie.Title);
		}

		return deleted.Entity;
	}
}