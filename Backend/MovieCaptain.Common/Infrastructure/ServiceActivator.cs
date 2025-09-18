using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MovieCaptain.Common.Infrastructure;

public static class ServiceActivator
{
	public static void AddGmail(this IServiceCollection services)
	{
		services.TryAddScoped<IEmailProvider, GmailEmailProvider>();
	}
}