using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Identity.API.Models;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Exchange;
using MovieCaptain.Identity.Infrastructure;

namespace MovieCaptain.Identity.API;

[ApiController]
[Route("api/identity/people")]
public class PeopleController : ControllerBase
{
	private readonly ISender _sender;
	private readonly UserManager<Participant> _userManager;

	public PeopleController(ISender sender, UserManager<Participant> userManager)
	{
		_sender = sender;
		_userManager = userManager;
	}

	[HttpGet]
	[Route("discover")]
	public async Task<ActionResult<AccountInfo>> GetPeople(
		[FromQuery] string? name = null,
		[FromQuery] string? lastName = null,
		[FromQuery] string? email = null)
	{
		try
		{
			string? value = name ?? lastName ?? email;
			if (value is null)
				return BadRequest("At least one of the parameters must be provided");
			//TODO: Search by full name
			Participant? person =
				await _sender.Send(new FindUserQuery(value));
			if (person is null) return NotFound();
			string role = (await _userManager.GetRolesAsync(person)).Single();
			return Ok(new AccountInfo(person, role));
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost]
	[Route("import")]
	[Authorize(Policy = KnownAuthorizationPolicies.AdminAccessOnly)]
	public async Task<IActionResult> ImportPeople([FromBody] ImportPersonRequest[] people)
	{
		try
		{
			int count = 0;
			foreach (ImportPersonRequest person in people)
			{
				IdentityResult response = await _sender.Send(new RegisterParticipantCommand(
					email: person.Email,
					password: PasswordGenerator.GenerateSecurePassword(),
					name: person.Name,
					surname: person.Surname));

				if (response.Succeeded)
				{
					count += 1;
				}
			}

			return Ok($"Imported {count}/{people.Length} people.");
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}