using MediatR;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Reviews.Commands;

public class EditReviewCommand(Guid reviewId, string content, string title, int rating) : IRequest<Review>
{
	public Guid ReviewId { get; } = reviewId;
	public string Content { get; } = content;
	public string Title { get; } = title;
	public int Rating { get; } = rating;
}