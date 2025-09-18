using MediatR;

namespace MovieCaptain.Recommendations.Application.Commands;

public class AddMoviePreferenceCommand(Guid movieId) : IRequest
{
	public Guid MovieId { get; } = movieId;
}