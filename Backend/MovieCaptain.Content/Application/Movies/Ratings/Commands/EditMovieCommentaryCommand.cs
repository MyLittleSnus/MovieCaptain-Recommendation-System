using MediatR;
using MovieCaptain.Content.Domain.Commentaries;

namespace MovieCaptain.Content.Application.Movies.Ratings.Commands;

public class EditMovieCommentaryCommand(Guid commentId, string text, int stars) : IRequest<MovieCommentary>
{
	public Guid CommentId { get; } = commentId;
	public string Text { get; } = text;
	public int Stars { get; } = stars;
}