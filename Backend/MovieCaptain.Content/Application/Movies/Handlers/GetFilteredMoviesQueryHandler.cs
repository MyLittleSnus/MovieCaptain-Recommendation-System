using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Movies.Handlers;

public class GetFilteredMoviesQueryHandler : IRequestHandler<GetFilteredMoviesQuery, IEnumerable<Movie>>
{
	private readonly ContentDbContext _context;

	public GetFilteredMoviesQueryHandler(ContentDbContext context)
	{
		_context = context;
	}


	public async Task<IEnumerable<Movie>> Handle(GetFilteredMoviesQuery request, CancellationToken cancellationToken)
	{
		IQueryable<Movie> query = _context.Movies.AsQueryable();

		if (!string.IsNullOrWhiteSpace(request.Filter.Title))
		{
			string lookFor = request.Filter.Title ?? string.Empty;
			query = query.Where(m => m.Title.ToLower().Contains(lookFor.ToLower()));
		}

		if (request.Filter.TagIds is not null && request.Filter.TagIds.Any())
		{
			query = query.Where(m => m.Tags.Any(t => request.Filter.TagIds.Contains(t.Id)));
		}

		if (request.Filter.GenreIds is not null && request.Filter.GenreIds.Any())
		{
			query = query.Where(m => m.Genres.Any(g => request.Filter.GenreIds.Contains(g.Id)));
		}

		if (request.Filter.IsUkrainian is not null)
		{
			query = query.Where(m => m.IsUkrainian == request.Filter.IsUkrainian);
		}

		if (request.Filter.ReleasedAfter is not null)
		{
			query = query.Where(m => m.Released >= request.Filter.ReleasedAfter);
		}

		if (request.Filter.ReleasedBefore is not null)
		{
			query = query.Where(m => m.Released <= request.Filter.ReleasedBefore);
		}

		if (!string.IsNullOrEmpty(request.Filter.SortBy))
		{
			bool descending = request.Filter.SortOrder?.ToLower() == "desc";

			query = request.Filter.SortBy.ToLower() switch
			{
				"title" => descending ? query.OrderByDescending(m => m.Title) : query.OrderBy(m => m.Title),
				"releasedate" => descending ? query.OrderByDescending(m => m.Released) : query.OrderBy(m => m.Released),
				_ => query
			};
		}

		if (request.Filter.PageSize is null || request.Filter.PageNumber is null)
			return await query.ToListAsync(cancellationToken);

		int skip = (request.Filter.PageNumber.Value - 1) * request.Filter.PageSize.Value;
		query = query.Skip(skip).Take(request.Filter.PageSize.Value);

		return await query
			.Include(m => m.Tags)
			.Include(m => m.Genres)
			.Include(m => m.CreatedBy)
			.Include(m => m.ModifiedBy)
			.ToListAsync(cancellationToken);
	}
}