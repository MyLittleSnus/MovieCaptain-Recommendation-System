using MassTransit;

using MediatR;
using MovieCaptain.Content.Application.Authors.Commands;
using MovieCaptain.Identity.Exchange.Messages;

namespace MovieCaptain.Content.Infrastructure.Consumers;

public class RemovePrivilegeMessageConsumer : IConsumer<RemovePrivilegeMessage>
{
	private readonly ISender _sender;

	public RemovePrivilegeMessageConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<RemovePrivilegeMessage> context)
	{
		await _sender.Send(new RemovePrivilegeCommand(context.Message.UserId));
	}
}