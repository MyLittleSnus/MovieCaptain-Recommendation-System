using Microsoft.AspNetCore.Identity;

namespace MovieCaptain.Identity.Domain;

public class Participant : IdentityUser<Guid>
{
	public string Name { get; set; } = string.Empty;

	public string Surname { get; set; } = string.Empty;

	public string Bio { get; set; } = string.Empty;

	public string RefreshToken { get; set; } = string.Empty;
	public DateTime? RefreshTokenExpiryTime { get; set; }

	public ICollection<Participant>? Friends { get; init; } = [];
	public ICollection<FriendRequest> SentFriendRequests { get; init; } = [];
	public ICollection<FriendRequest> ReceivedFriendRequests { get; init; } = [];
	public string FullName => $"{Name} {Surname}";
}