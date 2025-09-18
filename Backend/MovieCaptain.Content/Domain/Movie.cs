using MovieCaptain.Content.Domain.Commentaries;

namespace MovieCaptain.Content.Domain;

public class Movie : IContent
{
	public Guid Id { get; init; } = Guid.NewGuid();

	public string Title { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;

	public bool IsUkrainian { get; set; } = false;

	public string Country { get; set; }

	public DateOnly Released { get; set; } = default;

	public ICollection<Tag>? Tags { get; set; } = [];

	public ICollection<string> Actors { get; set; }

	public ICollection<Genre> Genres { get; set; } = [];

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
	public DateTime UpdatedAt { get; set; }

	public ICollection<Review>? Reviews { get; init; } = [];
	public ICollection<MovieCommentary>? Commentaries { get; init; } = [];

	public Author CreatedBy { get; init; }
	public Guid AuthorId { get; init; }

	public Author ModifiedBy { get; set; }
	public Guid ModifierId { get; init; }
}