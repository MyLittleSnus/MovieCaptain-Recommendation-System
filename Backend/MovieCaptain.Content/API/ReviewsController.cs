using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MovieCaptain.Content.API.Models;
using MovieCaptain.Content.API.Utils;
using MovieCaptain.Content.Application.Reviews.Commands;
using MovieCaptain.Content.Application.Reviews.Exceptions;
using MovieCaptain.Content.Application.Reviews.Queries;
using MovieCaptain.Content.Domain;

namespace MovieCaptain.Content.API;

[ApiController]
[Route("api/content/reviews")]
public class ReviewsController : ControllerBase
{
	private readonly ISender _sender;
	private readonly ILogger<ReviewsController> _logger;

	public ReviewsController(ISender sender, ILogger<ReviewsController> logger)
	{
		_sender = sender;
		_logger = logger;
	}

	[HttpGet]
	[Route("")]
	public async Task<ActionResult<IEnumerable<ReviewResponse>>> GetReviews()
	{
		IEnumerable<Review> reviews = await _sender.Send(new GetReviewsQuery());

		return reviews.Any()
			? Ok(reviews.Select(r => r.AsResponse()))
			: NoContent();
	}

	[HttpPost]
	[Route("")]
	[Authorize]
	public async Task<ActionResult<ReviewResponse>> CreateReview([FromBody] CreateReviewRequest request)
	{
		try
		{
			Review created = await _sender.Send(
				new AddMovieReviewCommand(request.MovieId, request.Title, request.Text, request.Rating));

			Review complete = await _sender.Send(new GetReviewByIdQuery(created.Id)) ?? throw new ReviewNotFoundException(created.Id);


			return Created($"api/content/reviews/{created.Id}", complete?.AsResponse());
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occured while creating review");
			return BadRequest(ex.Message);
		}
	}

	[HttpPatch]
	[Route("{reviewId:guid}")]
	public async Task<ActionResult<ReviewResponse>> UpdateReview(
		[FromRoute] Guid reviewId,
		[FromBody] UpdateReviewRequest request)
	{
		try
		{
			Review result = await _sender.Send(new EditReviewCommand(reviewId, request.Text, request.Title, request.Rating));

			return Ok(result.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	[Route("{reviewId:guid}")]
	public async Task<ActionResult> GetReviewById([FromRoute] Guid reviewId)
	{
		try
		{
			Review? review = await _sender.Send(new GetReviewByIdQuery(reviewId));

			return review is null ? NotFound() : Ok(review.AsResponse());
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet]
	[Route("filter")]
	public async Task<ActionResult> GetReviewFiltered([FromQuery] ReviewFilter filter)
	{
		IEnumerable<Review> result = await _sender.Send(new GetFilteredReviewsQuery(filter));

		return result.Any() ? Ok(result.Select(r => r.AsResponse())) : NoContent();
	}
}

public class ReviewFilter
{
	public string? Title { get; init; }
	public Guid? MovieId { get; init; }
	public int? Rating { get; init; }
}