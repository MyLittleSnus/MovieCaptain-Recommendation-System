using MassTransit;

using MediatR;

using MovieCaptain.Content.Exchange.Messages;
using MovieCaptain.Recommendations.Application.Commands;

namespace MovieCaptain.Recommendations.Infrastructure.Consumers;

public class MovieContentCreatedConsumer : IConsumer<MovieContentCreatedMessage>
{
	private readonly ISender _sender;

	public MovieContentCreatedConsumer(ISender sender)
	{
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<MovieContentCreatedMessage> context)
	{
		await _sender.Send(new CreateMovieProjectionCommand(context.Message.MovieContent));
	}
}