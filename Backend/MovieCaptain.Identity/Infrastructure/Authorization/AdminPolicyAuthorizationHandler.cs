using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;

using Microsoft.Extensions.Logging;

namespace MovieCaptain.Identity.Infrastructure.Authorization;

public class AdminPolicyAuthorizationHandler : IAuthorizationMiddlewareResultHandler
{
	private readonly ILogger<AdminPolicyAuthorizationHandler> _logger;

	private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

	public AdminPolicyAuthorizationHandler(ILogger<AdminPolicyAuthorizationHandler> logger)
	{
		_logger = logger;
	}

	public async Task HandleAsync(RequestDelegate next,
		HttpContext context,
		AuthorizationPolicy policy,
		PolicyAuthorizationResult authorizeResult)
	{
		if (!authorizeResult.Succeeded)
		{
			context.Response.StatusCode = StatusCodes.Status403Forbidden;
			IEnumerable<string> messages = authorizeResult.AuthorizationFailure?.FailureReasons
				.Select(reason => reason.Message) ?? [];
			context.Response.ContentType = "text/plain";
			await context.Response.WriteAsync(string.Join("\n", messages));

			return;
		}

		await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
	}
}