using MediatR;

namespace MovieCaptain.Identity.Application.Commands;

public class AcceptFriendRequestCommand(Guid requestId) : IRequest
{

	public Guid RequestId { get; set; } = requestId;
}