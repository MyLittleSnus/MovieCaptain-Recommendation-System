using MovieCaptain.Common.Models;
using MovieCaptain.Identity.Exchange.Models;

namespace MovieCaptain.Identity.Exchange.Messages;

public class UserRegisteredMessage : ModuleExchangeMessage
{
	// public UserRegisteredMessage(Guid userId, string name, string surname)
	// {
	// 	Identity = new IdentityDTO
	// 	{
	// 		Id = userId,
	// 		Name = name,
	// 		LastName = surname,
	// 	};
	// }

	public UserRegisteredMessage(IdentityDTO identity)
	{
		Identity = identity;
	}

	public IdentityDTO Identity { get; init; }
}