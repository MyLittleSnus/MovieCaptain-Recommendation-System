using MediatR;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Reviews.Commands;

public class AddMovieReviewCommand(Guid movieId, string title, string text, int rating) : IRequest<Review>
{
	public Guid MovieId { get; } = movieId;
	public string Title { get; } = title;
	public string Text { get; } = text;
	public int Rating { get; } = rating;
}