using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.Domain;

public class Review : IContent, IReactionTarget<ReviewReaction>
{
	public Guid Id { get; init; } = Guid.NewGuid();

	public Movie Movie { get; init; }
	public Guid MovieId { get; init; }

	public string Title { get; set; } = string.Empty; //TODO: Validate for empty input and set minimal length in database restrictions

	public string Text { get; set; } //TODO: Validate for empty input and set minimal length in database restrictions

	public int Rating
	{
		get => _rating;
		set
		{
			_rating = value switch
			{
				<= 0 => 1,
				> 5 => 5,
				_ => value
			};
		}
	}

	private int _rating = 1;

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public Guid AuthorId { get; init; } = Guid.Empty;
	public Author Author { get; init; }

	public DateTime UpdatedAt { get; init; }

	public bool IsDeleted { get; init; } = false;

	public DateTime DeletedAt { get; init; }

	public ICollection<ReviewReaction>? Reactions { get; init; } = [];
	public ICollection<ReviewCommentary>? Commentaries { get; init; } = [];
}