using MediatR;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Reviews.Queries;

public class GetReviewsQuery : IRequest<IEnumerable<Review>>;