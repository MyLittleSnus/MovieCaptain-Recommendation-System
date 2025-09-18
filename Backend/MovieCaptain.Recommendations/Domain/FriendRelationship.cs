namespace MovieCaptain.Recommendations.Domain;

public class FriendRelationship
{
	public Guid ViewerId { get; set; }
	public Viewer Viewer { get; set; }

	public Guid FriendId { get; set; }
	public Viewer Friend { get; set; }
}