using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Movies.Handlers;

public class GetMovieQueryHandler : IRequestHandler<GetMovieQuery, Movie?>
{
	private readonly ContentDbContext _context;

	public GetMovieQueryHandler(ContentDbContext context)
	{
		_context = context;
	}

	public async Task<Movie?> Handle(GetMovieQuery request, CancellationToken cancellationToken)
	{
		return await _context.Movies.Include(m => m.Commentaries).ThenInclude(c => c.Author)
			.FirstOrDefaultAsync(m => m.Id == request.MovieId, cancellationToken: cancellationToken);
	}
}