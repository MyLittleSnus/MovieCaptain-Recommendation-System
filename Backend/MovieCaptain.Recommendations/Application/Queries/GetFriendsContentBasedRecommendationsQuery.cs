using MediatR;
using MovieCaptain.Recommendations.Application.Models;
using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.Application.Queries;

public class GetFriendsBasedRecommendationsQuery : IRequest<IEnumerable<RecommendationOutput>>;