using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using MovieCaptain.Common.Services;

using ExecutionContext = MovieCaptain.Common.Services.ExecutionContext;

namespace MovieCaptain.Common.Extensions;

public static class ServiceActivator
{
	public static void AddExecutionContextServices(this IServiceCollection services)
	{
		services.TryAddScoped<ExecutionContextStore>();
		services.TryAddScoped<ExecutionContextAccessor>();
		services.TryAddScoped<ExecutionContextFactory>();
	}
}