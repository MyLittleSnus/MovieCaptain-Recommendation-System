using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Content.API.Models;
using MovieCaptain.Content.API.Utils;
using MovieCaptain.Content.Application.Reviews.Commentary.Commands;
using MovieCaptain.Content.Domain.Commentaries;

namespace MovieCaptain.Content.API;

[ApiController]
[Route("api/content/reviews/{reviewId:guid}/commentaries")]
[Authorize]
public class ReviewCommentaryController : ControllerBase
{
	private readonly ISender _sender;

	public ReviewCommentaryController(ISender sender)
	{
		_sender = sender;
	}

	[HttpPut]
	public async Task<ActionResult<ReviewCommentResponse>> AddReviewComment(
		[FromRoute] Guid reviewId,
		[FromBody] ReviewCommentaryPostRequest postRequest)
	{
		try
		{
			ReviewCommentary result = await _sender.Send(new AddReviewCommentaryCommand(reviewId, postRequest.Content));

			return Ok(result.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPatch]
	[Route("{commentId:guid}")]
	public async Task<ActionResult> EditReviewComment(
		[FromRoute] Guid commentId,
		[FromBody] ReviewCommentaryPostRequest postRequest)
	{
		try
		{
			ReviewCommentary result =
				await _sender.Send(new EditReviewCommentaryCommand(commentId, postRequest.Content));

			return Ok(result.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpDelete]
	[Route("{commentId:guid}")]
	public async Task<ActionResult> DeleteReviewComment([FromRoute] Guid commentId)
	{
		try
		{
			await _sender.Send(new DeleteReviewCommentaryCommand(commentId));

			return Ok("Comment has been deleted");
		}
		catch(Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}