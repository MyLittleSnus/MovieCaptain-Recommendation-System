using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Identity.API.Models;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;

namespace MovieCaptain.Identity.API;

[ApiController]
[Route("api/identity/friends")]
[Authorize]
public class FriendsController : ControllerBase
{
	private readonly ISender _sender;
	private readonly UserManager<Participant> _userManager;

	public FriendsController(ISender sender, UserManager<Participant> userManager)
	{
		_sender = sender;
		_userManager = userManager;
	}

	[HttpPost]
	[Route("invite")]
	public async Task<IActionResult> SendFriendRequest([FromBody] FriendRequestPostObject request)
	{
		try
		{
			await _sender.Send(new SendFriendRequestCommand(request.Id, request.Message));

			return Ok();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost]
	[Route("accept/{id:guid}")]
	public async Task<IActionResult> AcceptFriendRequest([FromRoute] Guid id)
	{
		try
		{
			await _sender.Send(new AcceptFriendRequestCommand(id));

			return Ok();
		}
		catch(Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	public async Task<IActionResult> GetFriendsList()
	{
		try
		{
			IEnumerable<Participant> friends = await _sender.Send(new GetFriendsListQuery());
			List<Participant> friendsList = friends.ToList();

			return friendsList.Count != 0
				? Ok(friendsList.Select(f => new AccountInfo(f, _userManager.GetRolesAsync(f).Result.Single())))
				: NoContent();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpDelete]
	[Route("{friendId:guid}")]
	public async Task<IActionResult> RemoveFriend([FromRoute] Guid friendId)
	{
		try
		{
			await _sender.Send(new DeleteFromFriendsCommand(friendId));

			return Ok();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	[Route("pending/incoming")]
	public async Task<ActionResult<FriendRequestResponse>> GetPendingFriendRequests()
	{
		try
		{
			IEnumerable<FriendRequest> requests = await _sender.Send(new GetPendingFriendRequestsToMeQuery());
			return Ok(requests.Select(r => new FriendRequestResponse
			{
				Id=r.Id,
				Message = r.Message,
				From = new AccountInfo(r.From, _userManager.GetRolesAsync(r.From).Result.Single())
			}));
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}