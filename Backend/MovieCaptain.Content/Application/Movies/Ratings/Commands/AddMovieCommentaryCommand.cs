using MediatR;
using MovieCaptain.Content.Domain.Commentaries;

namespace MovieCaptain.Content.Application.Movies.Ratings.Commands;

public class AddMovieCommentaryCommand(Guid movieId, string text, int stars) : IRequest<MovieCommentary>
{
	public Guid MovieId { get; } = movieId;
	public string Text { get; } = text;
	public int Stars { get; } = stars;
}