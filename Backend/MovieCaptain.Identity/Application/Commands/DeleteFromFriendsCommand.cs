using MediatR;

namespace MovieCaptain.Identity.Application.Commands;

public class DeleteFromFriendsCommand(Guid friendId) : IRequest
{
	public Guid FriendId { get; } = friendId;
}