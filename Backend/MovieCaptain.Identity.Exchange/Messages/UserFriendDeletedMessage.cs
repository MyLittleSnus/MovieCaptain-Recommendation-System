using MovieCaptain.Common.Models;

namespace MovieCaptain.Identity.Exchange.Messages;

public class UserFriendDeletedMessage(Guid identityId, Guid friendId) : ModuleExchangeMessage
{
	public Guid IdentityId { get; } = identityId;
	public Guid FriendId { get; } = friendId;
}