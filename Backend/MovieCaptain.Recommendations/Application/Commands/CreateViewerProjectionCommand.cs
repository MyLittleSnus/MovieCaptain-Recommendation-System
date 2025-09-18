using MediatR;
using MovieCaptain.Identity.Exchange.Models;

namespace MovieCaptain.Recommendations.Application.Commands;

public class CreateViewerProjectionCommand(IdentityDTO identity) : IRequest
{
	public IdentityDTO Identity { get; } = identity;
}