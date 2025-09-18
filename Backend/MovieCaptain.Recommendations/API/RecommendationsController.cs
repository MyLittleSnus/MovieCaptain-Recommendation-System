using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieCaptain.Recommendations.API.Models;
using MovieCaptain.Recommendations.Application.Handlers;
using MovieCaptain.Recommendations.Application.Models;
using MovieCaptain.Recommendations.Application.Queries;
using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.API;

[ApiController]
[Route("api/recommendations")]
public class RecommendationsController : ControllerBase
{
	private readonly ISender _sender;

	public RecommendationsController(ISender sender)
	{
		_sender = sender;
	}

	[HttpGet]
	[Route("personal")]
	[Authorize]
	public async Task<IActionResult> GetPersonalContentBasedRecommendations(
		[FromQuery] int pageSize = 10,
		[FromQuery] int pageNumber = 1)
	{
		try
		{
			if (pageNumber <= 0)
				pageNumber = 1;
			IEnumerable<RecommendationOutput> recommendations = await _sender.Send(
				new GetPersonalContentBasedRecommendationsQuery(pageSize, pageNumber - 1));

			return Ok(recommendations.Select(r => new RecommendedMovieResponse
			{
				Movie = new MovieResponse
				{
					Country = r.Movie.Country,
					Description = r.Movie.Description,
					Id = r.Movie.Id,
					Released = r.Movie.Released,
					Title = r.Movie.Title,
				},
				Similarity = (decimal)Math.Round(r.SimilarityRate, 4)
			}));
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	[Route("friends")]
	[Authorize]
	public async Task<IActionResult> GetFriendsContentBasedRecommendations()
	{
		try
		{
			IEnumerable<RecommendationOutput> recommendations = await _sender.Send(new GetFriendsBasedRecommendationsQuery());
			List<RecommendationOutput> recommendationsList = recommendations.ToList();

			return recommendationsList.Count != 0
				? Ok(recommendationsList.Select(r => new RecommendedMovieResponse()
				{
					Movie = new MovieResponse
					{
						Country = r.Movie.Country,
						Description = r.Movie.Description,
						Id = r.Movie.Id,
						Released = r.Movie.Released,
						Title = r.Movie.Title,
					},
					Similarity = (decimal)Math.Round(r.SimilarityRate, 4)
				}))
				: NoContent();
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}