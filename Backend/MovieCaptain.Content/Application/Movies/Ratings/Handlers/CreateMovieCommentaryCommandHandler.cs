using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Exceptions;
using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Application.Movies.Ratings.Commands;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Content.Infrastructure.Persistence;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Movies.Ratings.Handlers;

public class CreateMovieCommentaryCommandHandler : IRequestHandler<AddMovieCommentaryCommand, MovieCommentary>
{
	private readonly ContentDbContext _dbContext;
	private readonly ExecutionContext? _executionContext;
	private readonly ISender _sender;
	private readonly IPublishEndpoint _publishEndpoint;

	public CreateMovieCommentaryCommandHandler(
		ContentDbContext dbContext,
		ExecutionContextAccessor executionContextAccessor,
		ISender sender,
		IPublishEndpoint publishEndpoint)
	{
		_dbContext = dbContext;
		_sender = sender;
		_publishEndpoint = publishEndpoint;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<MovieCommentary> Handle(AddMovieCommentaryCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author = _dbContext.Authors.FirstOrDefault(a => a.Id == identityId) ?? throw new AuthorNotFoundException(identityId);
		Movie movie = await _sender.Send(new GetMovieQuery(request.MovieId), cancellationToken)
			?? throw new MovieNotFoundException(request.MovieId);

		EntityEntry<MovieCommentary> added = _dbContext.MovieCommentaries.Add(new MovieCommentary
		{
			AuthorId = identityId,
			Author = author,
			MovieId = movie.Id,
			Text = request.Text,
			Stars = request.Stars
		});

		await _dbContext.SaveChangesAsync(cancellationToken);

		MovieCommentary newReaction = added.Entity;

		await _publishEndpoint.Publish(
			new MovieReactionAddedMessage(newReaction.MovieId, newReaction.Stars, newReaction.AuthorId), cancellationToken);

		return newReaction;
	}
}