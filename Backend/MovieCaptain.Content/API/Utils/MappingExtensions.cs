using MovieCaptain.Content.API.Models;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.API.Utils;

public static class MappingExtensions
{
	public static ReviewResponse AsResponse(this Review r)
	{
		return new ReviewResponse
		{
			Id = r.Id,
			Author = r.Author.AsResponse(),
			Comments = r.Commentaries?.Select(c => c.AsResponse()).ToList() ?? [],
			Movie = r.Movie.AsResponse(),
			Reactions = r.Reactions?
				.Select(reaction => new ReactionResponse
				{
					Name = reaction.Name,
					Author = reaction.Author.AsResponse(),
					CreatedAt = reaction.CreatedAt,
				}).ToList() ?? [],
			Text = r.Text,
			Title = r.Title
		};
	}

	public static MovieResponse AsResponse(this Movie m)
	{
		return new MovieResponse
		{
			Id = m.Id,
			Title = m.Title,
			Description = m.Description,
			ReleaseDate = m.Released,
			Country = m.Country,
			Tags = m.Tags?.Select(t => t.Name).ToList() ?? [],
			Actors = m.Actors.ToList(),
			Genres = m.Genres.Select(g => g.Name).ToList(),
			Commentaries = m.Commentaries?.Select(c => new MovieRatingResponse
			{
				Id = c.Id,
				Content = c.Text,
				Stars = c.Stars,
				CreatedAt = c.CreatedAt,
				Author = c.Author.AsResponse()
			}).ToList() ?? []
		};
	}

	public static MovieRatingResponse AsResponse(this MovieCommentary commentary)
	{
		return new MovieRatingResponse
		{
			Id = commentary.Id,
			Stars = commentary.Stars,
			Content = commentary.Text,
			Author = commentary.Author.AsResponse(),
			CreatedAt = commentary.CreatedAt,
		};
	}

	public static ReviewCommentResponse AsResponse(this Commentary commentary)
	{
		return new ReviewCommentResponse
		{
			Id = commentary.Id,
			Content = commentary.Text,
			Author = commentary.Author.AsResponse(),
			CreatedAt = commentary.CreatedAt,
			Reactions = commentary.Reactions?.Select(MapToResponse).ToList() ?? []
		};
	}

	private static ReactionResponse MapToResponse(Reaction reaction)
	{
		return new ReactionResponse
		{
			Name = reaction.Name,
			Author = reaction.Author.AsResponse(),
			CreatedAt = reaction.CreatedAt
		};
	}

	public static AuthorResponse AsResponse(this Author author)
	{
		return new AuthorResponse
		{
			Id = author.Id,
			Name = author.Name,
			LastName = author.Surname
		};
	}
}