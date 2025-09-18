namespace MovieCaptain.Identity.Exchange.Messages;

public class UserFriendAddedMessage
{
	public UserFriendAddedMessage(Guid friendId, Guid userId)
	{
		FriendId = friendId;
		UserId = userId;
	}

	public Guid FriendId { get; set; }
	public Guid UserId { get; set; }
}