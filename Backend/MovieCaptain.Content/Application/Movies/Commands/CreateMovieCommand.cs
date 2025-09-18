using MediatR;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.Application.Movies.Commands;

public class CreateMovieCommand(
	string title,
	string description,
	DateOnly released,
	string country,
	bool isUkrainian,
	List<Guid> tags,
	List<string> actors,
	List<Guid> genreIds) : IRequest<Movie>
{
	public string Title { get; } = title;
	public string Description { get; } = description;
	public DateOnly Released { get; } = released;
	public string Country { get; } = country;
	public bool IsUkrainian { get; } = isUkrainian;
	public List<string> Actors { get; } = actors;
	public List<Guid> GenreIds { get; } = genreIds;
	public List<Guid> Tags { get; } = tags;
}