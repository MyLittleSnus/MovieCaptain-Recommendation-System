using MediatR;

namespace MovieCaptain.Recommendations.Application.Commands;

public class CreateFriendRelationProjectionCommand(Guid userId, Guid friendId) : IRequest
{
	public Guid UserId { get; } = userId;
	public Guid FriendId { get; } = friendId;
}