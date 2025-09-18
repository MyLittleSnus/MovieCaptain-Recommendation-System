using MediatR;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Movies.Queries;

public class GetMovieQuery(Guid movieId) : IRequest<Movie?>
{
	public Guid MovieId { get; } = movieId;
}