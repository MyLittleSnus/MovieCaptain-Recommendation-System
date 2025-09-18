using MovieCaptain.Common.Models;
using MovieCaptain.Identity.Exchange.Models;

namespace MovieCaptain.Identity.Exchange.Messages;

public class FriendRequestIncomingMessage : ModuleExchangeMessage
{
	public IdentityDTO Sender { get; init; }
	public IdentityDTO Receiver { get; init; }
	public string RequestMessage { get; init; } = string.Empty;
}