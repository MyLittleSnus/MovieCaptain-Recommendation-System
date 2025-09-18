using MediatR;
using MovieCaptain.Content.Exchange.Models;

namespace MovieCaptain.Recommendations.Application.Commands;

public class CreateMovieProjectionCommand(MovieContentDto movieContent) : IRequest
{
	public MovieContentDto MovieContent { get; } = movieContent;
}