namespace MovieCaptain.Identity.API.Models;

public class FriendRequestResponse
{
	public Guid Id { get; set; }
	public string? Message { get; set; }
	public AccountInfo? From { get; set; }
}