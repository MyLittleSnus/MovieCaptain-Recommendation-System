using MassTransit;

using MediatR;

using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Recommendations.Application.Commands;

namespace MovieCaptain.Recommendations.Infrastructure.Consumers;

public class MovieReactionAddedMessageConsumer : IConsumer<MovieReactionAddedMessage>
{
	private readonly ISender _sender;

	public MovieReactionAddedMessageConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<MovieReactionAddedMessage> context)
	{
		await _sender.Send(new UpdateMoviePopularityCommand(context.Message.MovieId));
		await _sender.Send(new CreateMovieReactionProjectionCommand(
			viewerId: context.Message.AuthorId,
			movieId: context.Message.MovieId,
			stars: context.Message.Stars));
	}
}