using MediatR;
using MovieCaptain.Content.API;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Movies.Queries;

public class GetFilteredMoviesQuery(MovieFilter filter) : IRequest<IEnumerable<Movie>>
{
	public MovieFilter Filter { get; } = filter;
}