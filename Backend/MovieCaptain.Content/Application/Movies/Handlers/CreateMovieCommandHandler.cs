using MassTransit;
using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Movies.Commands;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Content.Exchange.Models;
using MovieCaptain.Content.Infrastructure.Persistence;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Movies.Handlers;

public class CreateMovieCommandHandler : IRequestHandler<CreateMovieCommand, Movie>
{
	private readonly ContentDbContext _context;
	private readonly IPublishEndpoint _publishEndpoint;
	private readonly ILogger<CreateMovieCommandHandler> _logger;
	private readonly ExecutionContext? _executionContext;

	public CreateMovieCommandHandler(
		ContentDbContext context,
		IPublishEndpoint publishEndpoint,
		ExecutionContextAccessor executionContextAccessor,
		ILogger<CreateMovieCommandHandler> logger)
	{
		_context = context;
		_publishEndpoint = publishEndpoint;
		_executionContext = executionContextAccessor.Get();
		_logger = logger;
	}

	public async Task<Movie> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author author =await _context.Authors.FirstOrDefaultAsync(a => a.Id == identityId, cancellationToken) ?? throw new AuthorNotFoundException(identityId);
		if (_context.Movies.Any(m => m.Title == request.Title))
			throw new ContentConflictException(nameof(Movie), request.Title);

		List<Guid> tagIds = request.Tags.ToList();
		List<Guid> genreIds = request.GenreIds.ToList();

		List<Genre> genres = await _context.Genres
			.ToListAsync(cancellationToken: cancellationToken);
		List<Tag> tags = await _context.Tags
			.ToListAsync(cancellationToken: cancellationToken);

		List<Genre> movieGenres = genres.Where(g => genreIds.Contains(g.Id)).ToList();
		List<Tag> movieTags = tags.Where(t => tagIds.Contains(t.Id)).ToList();

		Movie movie = new()
		{
			Title = request.Title,
			Description = request.Description,
			Released = request.Released,
			IsUkrainian = request.IsUkrainian,
			Tags = movieTags,
			Actors = request.Actors,
			Genres = movieGenres,
			Country = request.Country,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
			CreatedBy = author,
			ModifiedBy = author
		};

		EntityEntry<Movie> createdMovie =_context.Movies.Add(movie);

		try
		{
			await _context.SaveChangesAsync(cancellationToken);
			await _publishEndpoint.Publish(new MovieContentCreatedMessage
			{
				MovieContent = new MovieContentDto
				{
					AllGenres = genres.Select(g => g.Id).ToList(),
					AllTags = tags.Select(t => t.Id).ToList(),
					Description = movie.Description,
					MovieId = movie.Id,
					Name = movie.Title,
					Country = movie.Country,
					Popularity = 0,
					ReleaseDate = movie.Released,
					TagIds = movie.Tags.Select(t => t.Id).ToList(),
					IsUkrainian = movie.IsUkrainian,
					GenreIds = movie.Genres.Select(g => g.Id).ToList(),
				}
			}, cancellationToken);
		}
		catch(Exception ex)
		{
			_logger.LogError(ex, "Failed to create a movie {MovieName}", request.Title);

			throw ex;
		}

		return createdMovie.Entity;
	}
}