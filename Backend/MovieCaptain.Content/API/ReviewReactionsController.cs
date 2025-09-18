using MediatR;

using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.API;

[ApiController]
[Route("api/content/reactions/reviews/{id:guid}")]
public class ReviewReactionsController : ReactionControllerBase<ReviewReaction, Review>
{
	public ReviewReactionsController(ISender sender) : base(sender)
	{
	}
}