namespace MovieCaptain.Content.Domain;

public class Tag
{
	private Tag() { }

	public Tag(string name)
	{
		Name = name;
	}

	public Guid Id { get; init; } = Guid.NewGuid();

	public string Name { get; init; } = string.Empty;
}