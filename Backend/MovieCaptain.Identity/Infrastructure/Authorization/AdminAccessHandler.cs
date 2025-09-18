using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace MovieCaptain.Identity.Infrastructure.Authorization;

public class AdminAccessHandler : AuthorizationHandler<AdminAccessRequirement>
{
	private readonly ILogger<AdminAccessHandler> _logger;

	public AdminAccessHandler(ILogger<AdminAccessHandler> logger)
	{
		_logger = logger;
	}

	protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
		AdminAccessRequirement requirement)
	{
		if (context.User.IsInRole("Admin"))
		{
			context.Succeed(requirement);
		}
		else
		{
			_logger.LogWarning("User {Name} has tried to access an admin resource without being an administrator",
				context.User.Identity?.Name);
			context.Fail(new AuthorizationFailureReason(this,
				"Access denied: You must be an administrator to access this resource."));
		}

		return Task.CompletedTask;
	}
}