using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Content.API.Models;
using MovieCaptain.Content.API.Utils;
using MovieCaptain.Content.Application.Movies.Ratings.Commands;
using MovieCaptain.Content.Application.Reactions.Commands;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.API;

[ApiController]
[Route("api/content/movies/{movieId:guid}/ratings")]
[Authorize]
public class MovieRatingController : ControllerBase
{
	private readonly ISender _sender;

	public MovieRatingController(ISender sender)
	{
		_sender = sender;
	}

	[HttpPut]
	public async Task<ActionResult<MovieRatingResponse>> AddMovieRating(
		[FromRoute] Guid movieId,
		[FromBody] CreateMovieCommentaryRequest request)
	{
		try
		{
			MovieCommentary result =
				await _sender.Send(new AddMovieCommentaryCommand(movieId, request.Content, request.Stars));

			return Created($"api/content/movies/{result.MovieId}", result.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPatch]
	[Route("{commentId:guid}")]
	public async Task<ActionResult<MovieRatingResponse>> EditRating(
		[FromRoute] Guid movieId,
		[FromRoute] Guid commentId,
		[FromBody] UpdateMovieCommentaryRequest request)
	{
		try
		{
			MovieCommentary result = await _sender.Send(
				new EditMovieCommentaryCommand(commentId, request.Content, request.Stars));

			return Ok(result.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpDelete]
	[Route("{commentId:guid}")]
	public async Task<ActionResult> DeleteMovieRating([FromRoute] Guid commentId)
	{
		try
		{
			await _sender.Send(new RemoveMovieCommentaryCommand(commentId));

			return Ok("Comment has been deleted");
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}