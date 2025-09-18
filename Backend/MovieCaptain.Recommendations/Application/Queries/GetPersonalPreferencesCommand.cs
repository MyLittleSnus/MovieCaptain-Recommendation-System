using MediatR;
using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.Application.Queries;

public class GetPersonalPreferencesCommand : IRequest<IEnumerable<Movie>>;