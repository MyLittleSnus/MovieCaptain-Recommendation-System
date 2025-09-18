using MediatR;

namespace MovieCaptain.Recommendations.Application.Commands;

public class CreateMovieReactionProjectionCommand(Guid viewerId, Guid movieId, int stars) : IRequest
{
	public Guid MovieId { get; } = movieId;
	public Guid ViewerId { get; } = viewerId;
	public int Stars { get; } = stars;
}