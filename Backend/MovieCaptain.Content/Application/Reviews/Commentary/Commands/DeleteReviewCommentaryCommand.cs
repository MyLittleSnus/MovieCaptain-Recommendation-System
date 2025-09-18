using MediatR;

namespace MovieCaptain.Content.Application.Reviews.Commentary.Commands;

public class DeleteReviewCommentaryCommand(Guid reviewCommentId) : IRequest
{
	public Guid ReviewCommentId { get; } = reviewCommentId;
}