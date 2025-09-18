using MassTransit;

using MediatR;

using MovieCaptain.Identity.Exchange.Messages;
using MovieCaptain.Recommendations.Application.Commands;

namespace MovieCaptain.Recommendations.Infrastructure.Consumers;

public class FriendAddedConsumer : IConsumer<UserFriendAddedMessage>
{
	private readonly ISender _sender;

	public FriendAddedConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<UserFriendAddedMessage> context)
	{
		await _sender.Send(new CreateFriendRelationProjectionCommand(context.Message.UserId, context.Message.FriendId));
	}
}