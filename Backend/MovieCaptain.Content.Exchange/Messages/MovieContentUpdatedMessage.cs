using MovieCaptain.Common.Models;
using MovieCaptain.Content.Exchange.Models;

namespace MovieCaptain.Content.Exchange.Messages;

public class MovieContentUpdatedMessage : ModuleExchangeMessage
{
	public required MovieContentDto MovieContent { get; init; }
}