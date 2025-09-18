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

public class AcceptFriendRequestCommandHandler : IRequestHandler<AcceptFriendRequestCommand>
{
	private readonly ParticipantsContext _context;
	private readonly ExecutionContext? _executionContext;
	private readonly ILogger<AcceptFriendRequestCommandHandler> _logger;
	private readonly IPublishEndpoint _endpoint;

	public AcceptFriendRequestCommandHandler(
		ParticipantsContext context,
		ExecutionContextAccessor executionContextAccessor, ILogger<AcceptFriendRequestCommandHandler> logger, IPublishEndpoint endpoint)
	{
		_context = context;
		_logger = logger;
		_endpoint = endpoint;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task Handle(AcceptFriendRequestCommand request, CancellationToken cancellationToken)
	{
		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Participant identity = await _context.Participants.Include(p => p.Friends)
			.FirstOrDefaultAsync(
				predicate: p => p.Id == identityId,
				cancellationToken: cancellationToken) ?? throw new IdentityNotFoundException(identityId.ToString());
		FriendRequest friendRequest = await _context.FriendRequests
			.Include(fr => fr.From)
			.Include(friendRequest => friendRequest.To)
			.FirstOrDefaultAsync(
				predicate: fr => fr.Id == request.RequestId,
				cancellationToken: cancellationToken) ?? throw new FriendRequestNotFoundException();

		if (friendRequest.ToId != identity.Id) throw new UnauthorizedAccessException();

		identity.Friends?.Add(friendRequest.From);
		friendRequest.From.Friends?.Add(identity);
		_context.Update(identity);

		bool accepted = await _context.SaveChangesAsync(cancellationToken) > 0;
		if (accepted)
		{
			_context.FriendRequests.Remove(friendRequest);
			await _context.SaveChangesAsync(cancellationToken);
			_logger.LogInformation(
				"Friend request {RequestId} from {From} to {To} was accepted",
				friendRequest.Id, friendRequest.From.FullName, friendRequest.To.FullName);
			await _endpoint.Publish(new UserFriendAddedMessage(friendRequest.ToId, friendRequest.FromId), cancellationToken);
		}
		else
		{
			throw new InvalidOperationException("Friend request was not accepted");
		}
	}
}