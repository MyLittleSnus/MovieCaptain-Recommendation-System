using MediatR;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Movies.Queries;

public class GetMoviesQuery(int pageSize, int pageNumber) : IRequest<IEnumerable<Movie>>
{
	public int PageSize { get; } = pageSize;
	public int PageNumber { get; } = pageNumber;
}