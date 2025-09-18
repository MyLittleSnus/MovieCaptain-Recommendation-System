namespace MovieCaptain.Recommendations.Domain;

public class Viewer
{
	private Viewer() { }

	public Viewer(Guid participantId, string name, string surname)
	{
		Id = participantId;
		Name = name;
		Surname = surname;
	}

	public Guid Id { get; set; }

	public string Name { get; set; } = string.Empty;

	public string Surname { get; set; } = string.Empty;


	public ICollection<Movie>? Preferences { get; init; } = [];

	public ICollection<Viewer>? Friends { get; init; } = [];

	public ICollection<MovieRating>? Ratings { get; init; } = [];

	public string FullName => $"{Name} {Surname}";
}