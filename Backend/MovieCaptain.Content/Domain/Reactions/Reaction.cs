using MovieCaptain.Content.Domain.Commentaries;

namespace MovieCaptain.Content.Domain.Reactions;

public class Reaction
{
	public static List<string> Supported = [ "Like", "Dislike", "Funny" ];

	public static class RatedContent
	{
		public const string Review = "Review";
		public const string Commentary = "Commentary";
	}

	public enum ReactionType
	{
		Like,
		Dislike,
		Funny
	}

	private protected Reaction() { }

	public Guid Id { get; init; } =  Guid.NewGuid();

	public string Name { get; init; } = string.Empty;

	public Author Author { get; init; }
	public Guid AuthorId { get; init; }

	//public Guid TargetId { get; init; }

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public static Reaction Create(ReactionType type, Author author)
	{
		return new Reaction
		{
			Author = author,
			Name = type.ToString(),
			AuthorId = author.Id
		};
	}
}