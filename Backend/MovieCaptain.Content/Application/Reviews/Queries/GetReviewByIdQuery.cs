using MediatR;

using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Reviews.Queries;

public class GetReviewByIdQuery(Guid reviewId) : IRequest<Review?>
{
	public Guid ReviewId { get; } = reviewId;
}