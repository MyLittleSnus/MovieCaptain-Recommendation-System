using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.API;

[ApiController]
[Route("api/content/reactions/comments/{id:guid}")]
[Authorize]
public class CommentReactionsController : ReactionControllerBase<CommentReaction, Commentary>
{
	public CommentReactionsController(ISender sender) : base(sender)
	{
	}
}