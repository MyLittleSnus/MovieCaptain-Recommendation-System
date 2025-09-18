using MediatR;

namespace MovieCaptain.Identity.Application.Commands;

public class SendFriendRequestCommand(Guid personId, string? requestMessage = null) : IRequest
{
	public Guid PersonId { get; set; } = personId;
	public string RequestMessage { get; set; } = requestMessage ?? string.Empty;
}