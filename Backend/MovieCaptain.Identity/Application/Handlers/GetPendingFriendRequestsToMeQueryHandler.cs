using MediatR;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Common.Services;

using MovieCaptain.Identity.Application.Exceptions;
using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;


namespace MovieCaptain.Identity.Application.Handlers;

public class GetPendingFriendRequestsToMeQueryHandler :
	IRequestHandler<
		GetPendingFriendRequestsToMeQuery,
		IEnumerable<FriendRequest>>
{
	private readonly ExecutionContext? _executionContext;
	private readonly ParticipantsContext _context;

	public GetPendingFriendRequestsToMeQueryHandler(
		ExecutionContextAccessor executionContext,
		ParticipantsContext context)
	{
		_executionContext = executionContext.Get();
		_context = context;
	}

	public async Task<IEnumerable<FriendRequest>> Handle(GetPendingFriendRequestsToMeQuery requestToMe, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Participant participant = await _context.Participants
			.FirstOrDefaultAsync(
				predicate: p => p.Id == identityId,
				cancellationToken: cancellationToken)
			?? throw new IdentityNotFoundException(identityId.ToString());
		List<FriendRequest> friendRequests = await _context.FriendRequests
			.Include(f => f.From)
			.Where(f => f.ToId == participant.Id)
			.ToListAsync(cancellationToken: cancellationToken);

		return friendRequests;
	}
}