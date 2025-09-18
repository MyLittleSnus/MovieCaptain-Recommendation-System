namespace MovieCaptain.Content.Domain;

public class Language
{
	public Guid Id { get; init; } = Guid.NewGuid();

	public string Name { get; init; } = string.Empty;
}