namespace MovieCaptain.Content.Domain;

public class Genre
{
	public Guid Id { get; init; } = Guid.NewGuid();

	public string Name { get; init; }

	public ICollection<Movie>? Movies { get; init; } = [];
}