using MediatR;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Movies.Commands;

public class DeleteMovieCommand(Guid movieId) : IRequest<Movie>
{
	public Guid MovieId { get; } = movieId;
}