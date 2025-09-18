using MovieCaptain.Identity.Domain;

namespace MovieCaptain.Identity.API.Models;

public record AccountInfo
{
	public AccountInfo(Participant participant, string role) : this(
		participant.Id,
		participant.Email ?? string.Empty,
		participant.UserName ?? string.Empty,
		participant.Name,
		participant.Surname,
		participant.Bio, role)
	{

	}

	public AccountInfo(Guid Id, string Email, string UserName, string Name, string Surname, string Bio, string Role)
	{
		this.Id = Id;
		this.Email = Email;
		this.UserName = UserName;
		this.Name = Name;
		this.Surname = Surname;
		this.Bio = Bio;
		this.Role = Role;
	}

	public Guid Id { get; init; }
	public string Email { get; init; }
	public string UserName { get; init; }
	public string Name { get; init; }
	public string Surname { get; init; }
	public string Bio { get; init; }
	public string Role { get; init; }
}