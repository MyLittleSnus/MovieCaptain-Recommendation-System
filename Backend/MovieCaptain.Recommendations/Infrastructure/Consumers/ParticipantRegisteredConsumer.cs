using MassTransit;

using MediatR;

using MovieCaptain.Identity.Exchange.Messages;
using MovieCaptain.Recommendations.Application.Commands;

namespace MovieCaptain.Recommendations.Infrastructure.Consumers;

public class ParticipantRegisteredConsumer : IConsumer<UserRegisteredMessage>
{
	private readonly ISender _sender;

	public ParticipantRegisteredConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<UserRegisteredMessage> context)
	{
		await _sender.Send(new CreateViewerProjectionCommand(context.Message.Identity));
	}
}