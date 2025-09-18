using MovieCaptain.Common.Models;

namespace MovieCaptain.Identity.Exchange.Messages;

public class GrantPrivilegeMessage(Guid userId, string role) : ModuleExchangeMessage
{
	public Guid UserId { get; } = userId;
	public string Role { get; } = role;
}