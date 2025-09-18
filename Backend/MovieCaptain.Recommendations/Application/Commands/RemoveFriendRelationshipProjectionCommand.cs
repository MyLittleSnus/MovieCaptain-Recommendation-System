using MediatR;

namespace MovieCaptain.Recommendations.Application.Commands;

public class RemoveFriendRelationshipProjectionCommand : IRequest
{
	public RemoveFriendRelationshipProjectionCommand(Guid identityId, Guid friendId)
	{
		IdentityId = identityId;
		FriendId = friendId;
	}

	public Guid IdentityId { get; set; }
	public Guid FriendId { get; set; }
}