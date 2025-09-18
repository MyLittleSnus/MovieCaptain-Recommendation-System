namespace MovieCaptain.Content.API.Models;

public class MoviePostObject
{
	public string Title { get; init; }

	public string? Description { get; init; }

	public bool IsUkrainian { get; init; }

	public string Country { get; init; }

	public List<string> Actors { get; init; }

	public DateOnly ReleaseDate { get; init; }

	public List<Guid> TagIds { get; init; }

	public List<Guid> GenreIds { get; init; }
}