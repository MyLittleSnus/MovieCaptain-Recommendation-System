using MassTransit;

using MediatR;

using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Recommendations.Application.Commands;

namespace MovieCaptain.Recommendations.Infrastructure.Consumers;

public class MovieContentUpdatedMessageConsumer : IConsumer<MovieContentUpdatedMessage>
{
	private readonly ISender _sender;

	public MovieContentUpdatedMessageConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<MovieContentUpdatedMessage> context)
	{
		await _sender.Send(new UpdateMovieProjectionCommand(context.Message.MovieContent));
	}
}