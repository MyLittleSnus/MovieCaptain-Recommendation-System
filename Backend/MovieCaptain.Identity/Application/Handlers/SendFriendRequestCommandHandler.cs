using MassTransit;
using MassTransit.Transports;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCaptain.Common.Services;

using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Application.Exceptions;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Exchange.Messages;
using MovieCaptain.Identity.Exchange.Models;
using MovieCaptain.Identity.Infrastructure.Persistence;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;


namespace MovieCaptain.Identity.Application.Handlers;

public class SendFriendRequestCommandHandler : IRequestHandler<SendFriendRequestCommand>
{
	private readonly IPublishEndpoint _endpoint;
	private readonly ParticipantsContext _context;
	private readonly ExecutionContext? _executionContext;
	private readonly ILogger<SendFriendRequestCommandHandler> _logger;

	public SendFriendRequestCommandHandler(
		IPublishEndpoint endpoint,
		ParticipantsContext context,
		ExecutionContextAccessor executionContextAccessor,
		ILogger<SendFriendRequestCommandHandler> logger)
	{
		_endpoint = endpoint;
		_context = context;
		_logger = logger;
		_executionContext = executionContextAccessor.Get();
	}

	public async Task Handle(SendFriendRequestCommand request, CancellationToken cancellationToken)
	{
		Participant person = await _context.Participants
			.FirstOrDefaultAsync(
				predicate: p => p.Id == request.PersonId,
				cancellationToken: cancellationToken)
			?? throw new IdentityNotFoundException(request.PersonId.ToString());

		Guid identityId = _executionContext?.IdentityId ?? throw new UnauthorizedAccessException();
		Participant sender = await _context.Participants
			.FirstOrDefaultAsync(
				predicate: p => p.Id == identityId,
				cancellationToken: cancellationToken)
			?? throw new UnauthorizedAccessException();

		_context.FriendRequests.Add(new FriendRequest
		{
			FromId = sender.Id,
			ToId = person.Id,
			Message = request.RequestMessage
		});

		await _context.SaveChangesAsync(cancellationToken);

		_logger.LogInformation(
			"Friend request from {From} to {To} created",
			$"{sender.Name} {sender.Surname}",$"{person.Name} {person.Surname}");

		FriendRequestIncomingMessage message = new()
		{
			Sender = new IdentityDTO
			{
				Id = sender.Id,
				LastName = sender.Surname,
				Name = sender.Name
			},
			Receiver = new IdentityDTO
			{
				Id = person.Id,
				LastName = person.Surname,
				Name = person.Name
			},
			RequestMessage = request.RequestMessage
		};

		await _endpoint.Publish(message, cancellationToken);
	}
}