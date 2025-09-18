namespace MovieCaptain.Content.API.Models;

public class AuthorResponse
{
	public Guid Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public string LastName { get; init; } = string.Empty;
}