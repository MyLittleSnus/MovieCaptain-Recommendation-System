using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Domain;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

namespace MovieCaptain.Recommendations.Application.Handlers;

public class RemoveFriendRelationshipProjectionCommandHandler : IRequestHandler<RemoveFriendRelationshipProjectionCommand>
{
	private readonly RecommendationsDbContext _context;

	public RemoveFriendRelationshipProjectionCommandHandler(RecommendationsDbContext context)
	{
		_context = context;
	}

	public async Task Handle(RemoveFriendRelationshipProjectionCommand request, CancellationToken cancellationToken)
	{
		List<Viewer> viewers = await _context.Viewers
			.Where(v => v.Id == request.IdentityId || v.Id == request.FriendId)
			.ToListAsync(cancellationToken: cancellationToken);

		List<FriendRelationship> friendRelationshipRecords = await _context.FriendRelationships
			.Where(r => (r.FriendId == request.FriendId && r.ViewerId == request.IdentityId) || (r.FriendId == request.IdentityId && r.ViewerId == request.FriendId))
			.ToListAsync(cancellationToken: cancellationToken);

		if (viewers.Count != 2 || friendRelationshipRecords.Count != 2)
			throw new InvalidOperationException("Friend relationship was not valid");

		_context.FriendRelationships.RemoveRange(friendRelationshipRecords);

		await _context.SaveChangesAsync(cancellationToken);
	}
}