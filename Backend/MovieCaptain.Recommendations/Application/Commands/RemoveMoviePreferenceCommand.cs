using MediatR;

namespace MovieCaptain.Recommendations.Application.Commands;

public class RemoveMoviePreferenceCommand(Guid movieId) : IRequest
{
	public Guid MovieId { get; } = movieId;
}