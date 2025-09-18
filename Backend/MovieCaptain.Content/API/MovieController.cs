using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Content.API.Models;
using MovieCaptain.Content.API.Utils;
using MovieCaptain.Content.Application.Movies.Commands;
using MovieCaptain.Content.Application.Movies.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Identity.Exchange;

namespace MovieCaptain.Content.API;

[ApiController]
[Route("api/content/movies")]
public class MovieController : ControllerBase
{
	private readonly ISender _sender;

	public MovieController(ISender sender)
	{
		_sender = sender;
	}

	[HttpGet]
	[Route("{id:guid}")]
	public async Task<ActionResult<MovieResponse>> GetMovie([FromRoute] Guid id)
	{
		try
		{
			Movie? movie = await _sender.Send(new GetMovieQuery(id));

			return movie is not null ? Ok(movie.AsResponse()) : NotFound();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	public async Task<ActionResult<IEnumerable<MovieResponse>>> GetMovies(
		[FromQuery] int pageSize,
		[FromQuery] int pageNumber)
	{
		try
		{
			if (pageSize < 1)
			{
				pageSize = 1;
			}
			IEnumerable<Movie> moviesPage = await _sender.Send(new GetMoviesQuery(pageSize, pageNumber - 1));

			return Ok(moviesPage.Select(m => m.AsResponse()));
		}
		catch(Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost]
	[Route("import")]
	[Authorize(Policy = KnownAuthorizationPolicies.AdminAccessOnly)]
	public async Task<ActionResult<MovieResponse>> ImportRange([FromBody] MoviePostObject[] movies)
	{
		try
		{
			List<MovieResponse> response = [];
			foreach (MoviePostObject movie in movies)
			{
				Movie createdMovie = await _sender.Send(new CreateMovieCommand(
					title: movie.Title,
					description: movie.Description ?? string.Empty,
					released: movie.ReleaseDate,
					country: movie.Country,
					isUkrainian: movie.IsUkrainian,
					tags: movie.TagIds,
					actors: movie.Actors,
					genreIds: movie.GenreIds));

				response.Add(createdMovie.AsResponse());
			}

			return Ok(response);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost]
	[Route("")]
	[Authorize]
	public async Task<ActionResult<MovieResponse>> CreateMovie([FromBody] MoviePostObject movie)
	{
		try
		{
			Movie createdMovie = await _sender.Send(new CreateMovieCommand(
				title: movie.Title,
				description: movie.Description ?? string.Empty,
				released: movie.ReleaseDate,
				country: movie.Country,
				isUkrainian: movie.IsUkrainian,
				tags: movie.TagIds,
				actors: movie.Actors,
				genreIds: movie.GenreIds));

			return Created($"api/content/movies/{createdMovie.Id}", createdMovie.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPut]
	[Route("{movieId:guid}")]
	[Authorize]
	public async Task<ActionResult<Movie>> UpdateMovie(
		[FromRoute] Guid movieId,
		[FromBody] MoviePostObject movie)
	{
		try
		{
			Movie updatedMovie = await _sender.Send(
				new UpdateMovieCommand(
					movieId,
					movie.Title,
					movie.Description ?? string.Empty,
					movie.ReleaseDate,
					movie.Country,
					movie.IsUkrainian,
					movie.TagIds,
					movie.Actors,
					movie.GenreIds));

			return Ok(updatedMovie.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpDelete]
	[Route("{movieId:guid}")]
	[Authorize]
	public async Task<ActionResult<MovieResponse>> DeleteMovie([FromRoute] Guid movieId)
	{
		try
		{
			Movie deleted = await _sender.Send(new DeleteMovieCommand(movieId));

			return Ok(deleted.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	[Route("filter")]
	public async Task<ActionResult<IEnumerable<MovieResponse>>> GetFilteredMovies([FromQuery] MovieFilter filter)
	{
		if (filter.PageNumber <= 0)
		{
			filter.PageNumber = 1;

		}
		IEnumerable<Movie> result = (await _sender.Send(new GetFilteredMoviesQuery(filter))).ToList();

		return result.Any() ? Ok(result.Select(r => r.AsResponse())) : NoContent();
	}
}