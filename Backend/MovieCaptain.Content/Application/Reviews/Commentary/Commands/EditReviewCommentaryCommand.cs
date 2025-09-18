using MediatR;

namespace MovieCaptain.Content.Application.Reviews.Commentary.Commands;

public class EditReviewCommentaryCommand(Guid reviewCommentaryId, string content) : IRequest<Domain.Commentaries.ReviewCommentary>
{
	public Guid ReviewCommentaryId { get; } = reviewCommentaryId;
	public string Content { get; } = content;
}