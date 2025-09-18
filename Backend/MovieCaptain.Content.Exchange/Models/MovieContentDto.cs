namespace MovieCaptain.Content.Exchange.Models;

public class MovieContentDto
{
	public Guid MovieId { get; init; }

	public string Name { get; init; }

	public string Description { get; init; }
	public string Country { get; init; }

	public long Popularity { get; init; }

	public DateOnly ReleaseDate { get; init; }

	public bool IsUkrainian { get; set; } = false;
	public List<Guid> GenreIds { get; init; } = [];
	public List<Guid> TagIds { get; init; } = [];

	public List<Guid> AllGenres { get; init; } = [];
	public List<Guid> AllTags { get; init; } = [];
}