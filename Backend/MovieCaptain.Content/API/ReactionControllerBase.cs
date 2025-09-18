using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Content.Application.Reactions.Commands;

using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.API;

[ApiController]
[Authorize]
public abstract class ReactionControllerBase<TReactionType, TReactionTarget> : ControllerBase
	where TReactionTarget : class, IReactionTarget<TReactionType>
	where TReactionType : Reaction
{
	private readonly ISender _sender;

	protected ReactionControllerBase(ISender sender)
	{
		_sender = sender;
	}

	[HttpPatch]
	[Route("funny")]
	public async Task<ActionResult> AddFunnyReaction([FromRoute] Guid id)
	{
		try
		{
			await _sender.Send(new LeaveFunnyReactionCommand<TReactionTarget, TReactionType>(id));

			return Ok();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPatch]
	[Route("like")]
	public async Task<ActionResult<Reaction>> AddLikeReaction([FromRoute] Guid id)
	{
		try
		{
			await _sender.Send(new LeaveLikeReactionCommand<TReactionTarget, TReactionType>(id));

			return Ok();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPatch]
	[Route("dislike")]
	public async Task<ActionResult<Reaction>> AddDislikeReaction([FromRoute] Guid id)
	{
		try
		{
			await _sender.Send(new LeaveDislikeReactionCommand<TReactionTarget, TReactionType>(id));

			return Ok();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}