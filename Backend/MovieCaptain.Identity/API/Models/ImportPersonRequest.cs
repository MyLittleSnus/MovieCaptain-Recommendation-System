namespace MovieCaptain.Identity.API.Models;

public class ImportPersonRequest
{
	public string Name { get; set; } = string.Empty;
	public string Surname { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string Bio { get; set; } = string.Empty;
}