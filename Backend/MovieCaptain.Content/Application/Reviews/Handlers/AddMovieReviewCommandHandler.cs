using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Exceptions;
using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Application.Reviews.Commands;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Content.Infrastructure.Persistence;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Reviews.Handlers;

public class AddMovieReviewCommandHandler : IRequestHandler<AddMovieReviewCommand, Review>
{
	private readonly ContentDbContext _context;
	private readonly ExecutionContext? _executionContext;
	private readonly ILogger<AddMovieReviewCommandHandler> _logger;

	private readonly ISender _sender;
	private readonly IPublishEndpoint _endpoint;

	public AddMovieReviewCommandHandler(
		ContentDbContext dbContext,
		ISender sender,
		ExecutionContextAccessor executionContextAccessor,
		IPublishEndpoint endpoint, ILogger<AddMovieReviewCommandHandler> logger)
	{
		_context = dbContext;
		_sender = sender;
		_executionContext = executionContextAccessor.Get();
		_endpoint = endpoint;
		_logger = logger;
	}

	public async Task<Review> Handle(AddMovieReviewCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		if (!await _context.Authors.AnyAsync(a => a.Id == identityId, cancellationToken: cancellationToken))
			throw new AuthorNotFoundException(identityId);
		Movie movie = await _sender.Send(new GetMovieQuery(request.MovieId), cancellationToken)
			?? throw new MovieNotFoundException(request.MovieId);

		EntityEntry<Review> added = _context.Add(new Review
		{
			MovieId = movie.Id,
			Title = request.Title,
			Text = request.Text,
			Rating = request.Rating,
			AuthorId = identityId,
			UpdatedAt = DateTime.UtcNow,
		});

		Review addedReview = added.Entity;

		try
		{
			await _context.SaveChangesAsync(cancellationToken);
			await _endpoint.Publish(new MovieReactionAddedMessage(request.MovieId, addedReview.Rating, addedReview.AuthorId), cancellationToken);
		}
		catch(Exception ex)
		{
			_logger.LogError(ex, "Failed to add a review for author {AuthorId}", identityId);
		}

		return added.Entity;
	}
}