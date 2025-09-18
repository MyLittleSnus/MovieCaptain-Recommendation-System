namespace MovieCaptain.Identity.Exchange.Models;

public class IdentityDTO
{
	public Guid Id { get; init; }

	public string Name { get; init; }

	public string LastName { get; init; }

	public string TotalName => $"{Name} {LastName}";
}