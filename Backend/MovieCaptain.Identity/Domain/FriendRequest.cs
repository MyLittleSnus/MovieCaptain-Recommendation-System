namespace MovieCaptain.Identity.Domain;

public class FriendRequest
{
	public Guid Id { get; init; } = Guid.NewGuid();

	public string Message { get; init; } = string.Empty;


	public Participant From { get; init; }

	public Guid FromId { get; init; }


	public Participant To { get; init; }

	public Guid ToId { get; init; }
}