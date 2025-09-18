using MediatR;

namespace MovieCaptain.Content.Application.Reviews.Commands;

public class DeleteReviewCommand(Guid reviewId) : IRequest
{
	public Guid ReviewId { get; } = reviewId;
}