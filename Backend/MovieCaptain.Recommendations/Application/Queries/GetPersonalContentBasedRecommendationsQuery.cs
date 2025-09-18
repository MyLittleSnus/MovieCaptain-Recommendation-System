using MediatR;

using MovieCaptain.Recommendations.Application.Models;

namespace MovieCaptain.Recommendations.Application.Queries;

public class GetPersonalContentBasedRecommendationsQuery(int pageSize, int pageNumber) : IRequest<IEnumerable<RecommendationOutput>>
{
	public int PageSize { get; } = pageSize;
	public int PageNumber { get; } = pageNumber;
}