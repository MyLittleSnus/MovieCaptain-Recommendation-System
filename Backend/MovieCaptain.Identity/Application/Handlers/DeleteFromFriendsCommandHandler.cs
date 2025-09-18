using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MovieCaptain.Common.Services;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Application.Exceptions;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Exchange.Messages;
using MovieCaptain.Identity.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Identity.Application.Handlers;

public class DeleteFromFriendsCommandHandler : IRequestHandler<DeleteFromFriendsCommand>
{
	private readonly ParticipantsContext _context;
	private readonly ExecutionContext? _executionContext;
	private readonly IPublishEndpoint _endpoint;
	private readonly ILogger<DeleteFromFriendsCommandHandler> _logger;

	public DeleteFromFriendsCommandHandler(
		ParticipantsContext context,
		ExecutionContextAccessor executionContextAccessor,
		IPublishEndpoint endpoint,
		ILogger<DeleteFromFriendsCommandHandler> logger)
	{
		_context = context;
		_endpoint = endpoint;
		_logger = logger;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task Handle(DeleteFromFriendsCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Participant participant = await _context.Participants.Include(p => p.Friends).ThenInclude(f => f.Friends)
				.FirstOrDefaultAsync(p => p.Id == identityId, cancellationToken: cancellationToken) ??
			throw new IdentityNotFoundException(identityId.ToString());
		Participant? friend = participant.Friends?.FirstOrDefault(f => f.Id == request.FriendId);
		if (friend is null)
		{
			throw new FriendLinkNotFoundException();
		}

		participant.Friends?.Remove(friend);
		friend.Friends?.Remove(participant);

		_context.Update(participant);

		try
		{
			bool success = await _context.SaveChangesAsync(cancellationToken) > 0;
			if (success)
				await _endpoint.Publish(new UserFriendDeletedMessage(identityId, friend.Id), cancellationToken);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error deleting friend link");
		}
	}
}