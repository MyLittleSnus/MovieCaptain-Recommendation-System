using MediatR;

namespace MovieCaptain.Content.Application.Reviews.Commentary.Commands;

public class AddReviewCommentaryCommand(Guid reviewId, string content) : IRequest<Domain.Commentaries.ReviewCommentary>
{
	public Guid ReviewId { get; } = reviewId;
	public string Content { get; } = content;
}