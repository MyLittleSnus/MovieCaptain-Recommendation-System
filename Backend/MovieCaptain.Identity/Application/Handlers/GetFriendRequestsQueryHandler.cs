using MediatR;

using Microsoft.EntityFrameworkCore;
using MovieCaptain.Common.Services;
using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Identity.Application.Handlers;

public class GetFriendRequestsQueryHandler : IRequestHandler<GetFriendRequestsQuery, IEnumerable<FriendRequest>>
{
	private readonly ParticipantsContext _context;
	private readonly ExecutionContext? _executionContext;

	public GetFriendRequestsQueryHandler(
		ParticipantsContext context,
		ExecutionContextAccessor executionContextAccessor)
	{
		_context = context;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<IEnumerable<FriendRequest>> Handle(GetFriendRequestsQuery request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();

		return await _context.FriendRequests
			.Where(fr => fr.ToId == request.IdentityId && fr.FromId == identityId)
			.ToListAsync(cancellationToken: cancellationToken);
	}
}