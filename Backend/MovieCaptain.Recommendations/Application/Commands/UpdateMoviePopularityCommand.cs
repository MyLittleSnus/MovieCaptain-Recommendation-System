using MediatR;

namespace MovieCaptain.Recommendations.Application.Commands;

public class UpdateMoviePopularityCommand(Guid movieId) : IRequest
{
	public Guid MovieId { get; } = movieId;
}