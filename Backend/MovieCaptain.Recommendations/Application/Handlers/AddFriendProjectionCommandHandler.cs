using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class CreateFriendRelationProjectionCommandHandler : IRequestHandler<CreateFriendRelationProjectionCommand>
{
	private readonly RecommendationsDbContext _context;

	public CreateFriendRelationProjectionCommandHandler(RecommendationsDbContext context)
	{
		_context = context;
	}

	public async Task Handle(CreateFriendRelationProjectionCommand request, CancellationToken cancellationToken)
	{
		if (_context.FriendRelationships.Any(f => f.FriendId == request.FriendId && f.ViewerId == request.UserId))
			throw new InvalidOperationException("Friend relation already exists");

		Viewer viewer = await _context.Viewers
				.FirstOrDefaultAsync(v => v.Id == request.UserId, cancellationToken: cancellationToken)
			?? throw new InvalidOperationException($"Viewer {request.UserId} not found");

		Viewer friend = await _context.Viewers
				.FirstOrDefaultAsync(v => v.Id == request.FriendId, cancellationToken: cancellationToken)
			?? throw new InvalidOperationException($"Viewer {request.UserId} not found");

		_context.FriendRelationships.Add(new FriendRelationship
		{
			FriendId = friend.Id,
			ViewerId = viewer.Id,
		});
		_context.FriendRelationships.Add(new FriendRelationship
		{
			FriendId = viewer.Id,
			ViewerId = friend.Id,
		});

		await _context.SaveChangesAsync(cancellationToken);
	}
}