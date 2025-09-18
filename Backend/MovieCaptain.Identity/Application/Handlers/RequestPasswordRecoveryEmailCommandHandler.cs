using MassTransit;

using MediatR;

using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Exchange.Messages;

namespace MovieCaptain.Identity.Application.Handlers;

public class RequestPasswordRecoveryEmailCommandHandler : IRequestHandler<RequestPasswordRecoveryEmailCommand>
{
	private readonly IPublishEndpoint _endpoint;

	public RequestPasswordRecoveryEmailCommandHandler(IPublishEndpoint endpoint)
	{
		_endpoint = endpoint;
	}

	public async Task Handle(RequestPasswordRecoveryEmailCommand request, CancellationToken cancellationToken)
	{
		await _endpoint.Publish(
			message: new PasswordRecoveryEmailRequestedMessage(request.Email, request.ResetToken),
			cancellationToken: cancellationToken);
	}
}