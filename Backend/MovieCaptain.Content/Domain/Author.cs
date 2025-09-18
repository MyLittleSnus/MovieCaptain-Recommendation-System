using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.Domain;

public class Author
{
	private Author() { }

	public Author(Guid participantId, string name, string surname, string bio)
	{
		Id = participantId;
		Name = name;
		Surname = surname;
		Bio = bio;
	}

	public Guid Id { get; init; } = Guid.NewGuid();

	public string Name { get; init; } = string.Empty;

	public string Surname { get; init; } = string.Empty;

	public string Bio { get; init; } = string.Empty;

	public bool HasAdminPrivilege { get; set; } = false;

	public ICollection<Review>? Reviews { get; init; } = [];
	public ICollection<Commentary>? Commentaries { get; init; } = [];
	public ICollection<Reaction>? Reactions { get; init; } = [];
	public ICollection<Movie> CreatedMovies { get; init; } = [];
	public string FullName => $"{Name} {Surname}";
}