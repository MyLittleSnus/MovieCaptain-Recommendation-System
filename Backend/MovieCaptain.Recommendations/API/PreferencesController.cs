using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Recommendations.API.Models;
using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Application.Queries;
using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.API;

[Authorize]
[ApiController]
[Route("api/recommendations/preferences")]
public class PreferencesController : ControllerBase
{
	private readonly ISender _sender;

	public PreferencesController(ISender sender)
	{
		_sender = sender;
	}

	[HttpPost("{movieId:guid}")]
	public async Task<IActionResult> AddPreference([FromRoute] Guid movieId)
	{
		try
		{
			await _sender.Send(new AddMoviePreferenceCommand(movieId));

			return Ok();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	public async Task<IActionResult> GetPreferences()
	{
		try
		{
			IEnumerable<Movie> preferences = await _sender.Send(new GetPersonalPreferencesCommand());

			return Ok(preferences.Select(m => new MovieResponse
			{
				Country = m.Country,
				Description = m.Description,
				Id = m.Id,
				Released = m.Released,
				Title = m.Title,
			}));
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpDelete("{movieId:guid}")]
	public async Task<IActionResult> RemovePreference([FromRoute] Guid movieId)
	{
		try
		{
			await _sender.Send(new RemoveMoviePreferenceCommand(movieId));

			return Ok();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}