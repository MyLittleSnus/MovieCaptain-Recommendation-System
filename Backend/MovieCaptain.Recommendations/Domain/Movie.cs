using MovieCaptain.Content.Exchange.Models;

namespace MovieCaptain.Recommendations.Domain;

public class Movie
{
	private Movie() { }

	public Movie(
		Guid movieContentId,
		string title,
		string description,
		DateOnly released,
		bool isUkrainian,
		string country,
		double[] vector)
	{
		Id = movieContentId;
		Title = title;
		Description = description;
		Released = released;
		Vector = vector;
		IsUkrainian = isUkrainian;
		Country = country;
	}

	public Movie(MovieContentDto movieContent, double[] vector)
		: this(
			movieContentId: movieContent.MovieId,
			title: movieContent.Name,
			description: movieContent.Description,
			released: movieContent.ReleaseDate,
			isUkrainian: movieContent.IsUkrainian,
			country: movieContent.Country,
			vector: vector) { }

	public Guid Id { get; init; }

	public string Title { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;

	public string Country { get; set; } = string.Empty;

	public DateOnly Released { get; set; } = default;

	public bool IsUkrainian { get; set; } = false;

	public double[] Vector { get; set; } = [];

	public int Reactions { get; set; } = 0;
}