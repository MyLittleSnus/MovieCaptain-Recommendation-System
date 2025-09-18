using MediatR;
using MovieCaptain.Identity.Domain;

namespace MovieCaptain.Identity.Application.Queries;

public class FindUserQuery(string value) : IRequest<Participant?>
{
	public string? Value { get; set; } = value;
}