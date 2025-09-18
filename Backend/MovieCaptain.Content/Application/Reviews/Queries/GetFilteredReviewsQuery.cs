using MediatR;

using MovieCaptain.Content.API;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Reviews.Queries;

public class GetFilteredReviewsQuery(ReviewFilter filter) : IRequest<IEnumerable<Review>>
{
	public ReviewFilter Filter { get; } = filter;
}