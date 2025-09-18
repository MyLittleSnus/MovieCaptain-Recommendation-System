using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieCaptain.Common.Services;
using MovieCaptain.Identity.Application.Exceptions;
using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Infrastructure.Persistence;
using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Identity.Application.Handlers;

public class GetFriendsListQueryHandler : IRequestHandler<GetFriendsListQuery, IEnumerable<Participant>>
{
	private readonly ParticipantsContext _context;
	private readonly ExecutionContext? _executionContext;

	public GetFriendsListQueryHandler(ParticipantsContext context, ExecutionContextAccessor executionContextAccessor)
	{
		_context = context;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task<IEnumerable<Participant>> Handle(GetFriendsListQuery request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Participant participant = await _context.Participants.Include(p => p.Friends)
			.FirstOrDefaultAsync(
				predicate: p => p.Id == identityId,
				cancellationToken: cancellationToken) ?? throw new IdentityNotFoundException(identityId.ToString());

		return participant.Friends ?? [];
	}
}