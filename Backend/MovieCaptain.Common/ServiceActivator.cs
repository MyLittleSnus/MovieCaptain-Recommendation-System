using Microsoft.Extensions.DependencyInjection;

using MovieCaptain.Common.Extensions;
using MovieCaptain.Common.Infrastructure;

namespace MovieCaptain.Common;

public static class ServiceActivator
{
	public static void AddSharedServices(this IServiceCollection services)
	{
		services.AddExecutionContextServices();
		services.AddGmail();
	}
}