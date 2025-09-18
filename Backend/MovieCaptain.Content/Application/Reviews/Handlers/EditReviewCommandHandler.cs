using MediatR;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using MovieCaptain.Common.Services;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Application.Reviews.Commands;
using MovieCaptain.Content.Application.Reviews.Exceptions;
using MovieCaptain.Content.Application.Reviews.Queries;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Content.Application.Reviews.Handlers;

public class EditReviewCommandHandler : IRequestHandler<EditReviewCommand, Review>
{
	private readonly ISender _sender;
	private readonly ExecutionContext? _executionContext;
	private readonly ContentDbContext _context;

	public EditReviewCommandHandler(
		ISender sender,
		ExecutionContextAccessor executionContextAccessor,
		ContentDbContext context)
	{
		_sender = sender;
		_context = context;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<Review> Handle(EditReviewCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId
			?? throw new InvalidOperationException("Identity was not resolved");

		Review review = await _sender.Send(new GetReviewByIdQuery(request.ReviewId), cancellationToken)
			?? throw new ReviewNotFoundException(request.ReviewId);

		if (review.AuthorId != identityId)
		{
			throw new ContentOwnershipViolationException();
		}

		review.Text = request.Content;
		review.Title = request.Title;
		review.Rating = request.Rating;

		EntityEntry<Review> updated = _context.Update(review);
		await _context.SaveChangesAsync(cancellationToken);

		return updated.Entity;
	}
}