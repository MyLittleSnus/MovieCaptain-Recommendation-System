using System.Security.Claims;

namespace MovieCaptain.Common.Services;

public class ExecutionContext(Guid identityId, ClaimsPrincipal user)
{
	public Guid? IdentityId { get; init; } = identityId;

	public ClaimsPrincipal? User { get; init; } = user;
}