using MassTransit;

using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MovieCaptain.Common.Extensions;
using MovieCaptain.Content.API;
using MovieCaptain.Content.Application.Movies.Ratings.Commands;
using MovieCaptain.Content.Application.Reactions.Handlers;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;
using MovieCaptain.Content.Infrastructure.Consumers;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content;

public static class ModuleActivator
{
	public static void ActivateContentModule(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<ContentDbContext>(opt =>
		{
			opt.UseNpgsql(configuration.GetConnectionString("identity"));
		});
		services.AddMediatR(opt =>
			opt.RegisterServicesFromAssemblies(typeof(AddMovieCommentaryCommand).Assembly, typeof(LeaveReactionCommandHandler<Commentary, CommentReaction>).Assembly));

		services
			.AddControllers()
			.PartManager
			.ApplicationParts
			.Add(new AssemblyPart(typeof(MovieController).Assembly));
	}

	public static void ConfigureContentConsumers(this IBusRegistrationConfigurator configurator)
	{
		configurator.AddConsumer<UserRegisteredConsumer>();
		configurator.AddConsumer<GrantPrivilegeMessageConsumer>();
		configurator.AddConsumer<RemovePrivilegeMessageConsumer>();
	}

	public static async Task<IEnumerable<(string Module, string Name)>> MigrateContentModule(this IServiceProvider provider)
	{
		IEnumerable<string> appliedMigrations = await provider.ApplyMigrations<ContentDbContext>();

		return appliedMigrations.Select(am => (Module: "Content", Name: am));
	}
}