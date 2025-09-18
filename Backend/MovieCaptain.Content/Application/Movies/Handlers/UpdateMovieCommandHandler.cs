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
using MovieCaptain.Content.Exchange.Models;
using MovieCaptain.Content.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Movies.Handlers;

public class UpdateMovieCommandHandler : IRequestHandler<UpdateMovieCommand, Movie>
{
	private readonly ContentDbContext _context;
	private readonly IPublishEndpoint _publishEndpoint;
	private readonly ILogger<UpdateMovieCommandHandler> _logger;
	private readonly ExecutionContext? _executionContext;

	public UpdateMovieCommandHandler(
		ContentDbContext context,
		IPublishEndpoint publishEndpoint,
		ExecutionContextAccessor executionContextAccessor,
		ILogger<UpdateMovieCommandHandler> logger)
	{
		_context = context;
		_publishEndpoint = publishEndpoint;
		_executionContext = executionContextAccessor.Get();
		_logger = logger;
	}

	public async Task<Movie> Handle(UpdateMovieCommand request, CancellationToken cancellationToken)
	{
		Guid modifierId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Author modifier = await _context.Authors
			.FirstOrDefaultAsync(
				predicate:a => a.Id == modifierId,
				cancellationToken: cancellationToken) ?? throw new AuthorNotFoundException(modifierId);
		Movie movie = await _context.Movies.FindAsync([request.MovieId], cancellationToken)
			?? throw new MovieNotFoundException(request.MovieId);

		if (modifier.HasAdminPrivilege is false && movie.ModifierId != modifier.Id)
			throw new ContentOwnershipViolationException();

		List<Guid> tagIds = request.Tags.ToList();
		List<Guid> genreIds = request.GenreIds.ToList();

		List<Genre> genres = await _context.Genres
			.ToListAsync(cancellationToken: cancellationToken);
		List<Tag> tags = await _context.Tags
			.ToListAsync(cancellationToken: cancellationToken);

		List<Genre> movieGenres = genres.Where(g => genreIds.Contains(g.Id)).ToList();
		List<Tag> movieTags = tags.Where(t => tagIds.Contains(t.Id)).ToList();

		movie.Title = request.Title;
		movie.Description = request.Description;
		movie.Released = request.Released != default ? request.Released : movie.Released;
		movie.IsUkrainian = request.IsUkrainian;
		movie.Country = request.Country;
		movie.Actors = request.Actors.ToList();
		movie.Tags = movieTags;
		movie.Genres = movieGenres;
		movie.UpdatedAt = DateTime.UtcNow;
		movie.ModifiedBy = modifier;

		EntityEntry<Movie> updated = _context.Movies.Update(movie);

		try
		{
			await _context.SaveChangesAsync(cancellationToken);
			await _publishEndpoint.Publish(new MovieContentUpdatedMessage
			{
				MovieContent = new MovieContentDto
				{
					MovieId = updated.Entity.Id,
					Name = updated.Entity.Title,
					Description = updated.Entity.Description,
					ReleaseDate = updated.Entity.Released,
					Country = updated.Entity.Country,
					IsUkrainian = updated.Entity.IsUkrainian,
					TagIds = updated.Entity.Tags?.Select(t => t.Id).ToList() ?? [],
					GenreIds = updated.Entity.Genres.Select(g => g.Id).ToList(),
					AllGenres = genres.Select(g => g.Id).ToList(),
					AllTags = tags.Select(t => t.Id).ToList(),
				}
			}, cancellationToken);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to update a movie {MovieName}", request.Title);
			throw new Exception($"Failed to update a movie: {ex.Message}", ex);
		}

		return updated.Entity;
	}
}