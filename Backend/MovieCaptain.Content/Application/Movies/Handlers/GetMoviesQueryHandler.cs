using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Movies.Handlers;

public class GetMoviesQueryHandler : IRequestHandler<GetMoviesQuery, IEnumerable<Movie>>
{
	private readonly ContentDbContext _context;

	public GetMoviesQueryHandler(ContentDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<Movie>> Handle(GetMoviesQuery request, CancellationToken cancellationToken)
	{
		List<Movie> movies = await _context.Movies
			.Skip(request.PageSize * request.PageNumber)
			.Take(request.PageSize)
			.OrderByDescending(m => m.Released)
			.ToListAsync(cancellationToken: cancellationToken);

		return movies;
	}
}