using MovieCaptain.Content.Application.Reactions.Handlers;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.Domain.Commentaries;

public class Commentary : IReactionTarget<CommentReaction>
{
	protected Commentary() { }

	public Guid Id { get; init; } = Guid.NewGuid();

	public string Text { get; set; } = string.Empty;

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public Author Author { get; init; }
	public Guid AuthorId { get; init; }

	public ICollection<CommentReaction>? Reactions { get; init; } = [];
}