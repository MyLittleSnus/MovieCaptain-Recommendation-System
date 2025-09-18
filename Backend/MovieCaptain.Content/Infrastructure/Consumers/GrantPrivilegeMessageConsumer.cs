using MassTransit;

using MediatR;

using MovieCaptain.Content.Application.Authors.Commands;
using MovieCaptain.Identity.Exchange.Messages;

namespace MovieCaptain.Content.Infrastructure.Consumers;

public class GrantPrivilegeMessageConsumer : IConsumer<GrantPrivilegeMessage>
{
	private readonly ISender _sender;

	public GrantPrivilegeMessageConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<GrantPrivilegeMessage> context)
	{
		await _sender.Send(new GrantPrivilegeCommand(context.Message.UserId));
	}
}