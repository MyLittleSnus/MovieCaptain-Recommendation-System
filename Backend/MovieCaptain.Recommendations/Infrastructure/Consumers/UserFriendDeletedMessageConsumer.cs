using MassTransit;
using MediatR;
using MovieCaptain.Identity.Exchange.Messages;
using MovieCaptain.Recommendations.Application.Commands;

namespace MovieCaptain.Recommendations.Infrastructure.Consumers;

public class UserFriendDeletedMessageConsumer : IConsumer<UserFriendDeletedMessage>
{
	private readonly ISender _sender;

	public UserFriendDeletedMessageConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<UserFriendDeletedMessage> context)
	{
		await _sender.Send(new RemoveFriendRelationshipProjectionCommand(context.Message.IdentityId, context.Message.FriendId));
	}
}