using MediatR;
using MovieCaptain.Content.Domain.Commentaries;

namespace MovieCaptain.Content.Application.Movies.Ratings.Commands;

public class RemoveMovieCommentaryCommand(Guid movieCommentaryId) : IRequest
{
	public Guid MovieCommentaryId { get; } = movieCommentaryId;
}