using MassTransit;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MovieCaptain.Common.Extensions;
using MovieCaptain.Recommendations.API;
using MovieCaptain.Recommendations.Application.Commands;
using MovieCaptain.Recommendations.Infrastructure;
using MovieCaptain.Recommendations.Infrastructure.Algorithms;
using MovieCaptain.Recommendations.Infrastructure.Algorithms.Abstractions;
using MovieCaptain.Recommendations.Infrastructure.Consumers;
using MovieCaptain.Recommendations.Infrastructure.Persistence;

namespace MovieCaptain.Recommendations;

public static class ModuleActivator
{
	public static void ActivateRecommendationsModule(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<RecommendationsDbContext>(opt =>
		{
			opt.UseNpgsql(configuration.GetConnectionString("recommendations"));
		});
		services.AddMediatR(opt => opt.RegisterServicesFromAssemblies(typeof(CreateMovieProjectionCommand).Assembly));
		services.TryAddTransient<IContentBasedRecommendationSystem, CosineRecommendationSystem>();
		services
			.AddControllers()
			.PartManager
			.ApplicationParts
			.Add(new AssemblyPart(typeof(RecommendationsController).Assembly));
	}

	public static void ConfigureRecommendationsConsumers(this IBusRegistrationConfigurator configurator)
	{
		configurator.AddConsumer<FriendAddedConsumer>();
		configurator.AddConsumer<MovieContentCreatedConsumer>();
		configurator.AddConsumer<MovieReactionAddedMessageConsumer>();
		configurator.AddConsumer<MovieContentUpdatedMessageConsumer>();
		configurator.AddConsumer<ParticipantRegisteredConsumer>();
		configurator.AddConsumer<MovieContentDeletedMessageConsumer>();
		configurator.AddConsumer<UserFriendDeletedMessageConsumer>();
	}

	public static async Task<IEnumerable<(string Module, string Name)>> MigrateRecommendationsModule(this IServiceProvider provider)
	{
		IEnumerable<string> appliedMigrations = await provider.ApplyMigrations<RecommendationsDbContext>();

		return appliedMigrations.Select(am => (Module: "Recommendations", Name: am));
	}
}