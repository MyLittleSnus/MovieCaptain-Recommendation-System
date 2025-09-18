using System.Security.Claims;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

using MovieCaptain.Common.Services;

namespace MovieCaptain.Common.Middlewares;

public class ExecutionContextResolverMiddleware
{
	private readonly RequestDelegate _next;

	public ExecutionContextResolverMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		if (!(context.User.Identity?.IsAuthenticated ?? false) ||
			string.IsNullOrWhiteSpace(context.User.Identity.Name))
		{
			await _next(context);
			return;
		}

		string? id = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

		bool identityIdValid = Guid.TryParse(id, out Guid identityId);
		if (identityIdValid is false)
		{
			await _next(context);
			return;
		}

		ExecutionContextFactory? factory = context.RequestServices.GetService<ExecutionContextFactory>();
		factory?.Create(identityId, context.User);

		await _next(context);
	}
}