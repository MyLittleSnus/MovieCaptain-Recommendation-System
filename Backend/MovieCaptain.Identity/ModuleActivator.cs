using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using MovieCaptain.Common.Extensions;
using MovieCaptain.Common.Infrastructure.Options;
using MovieCaptain.Identity.API;
using MovieCaptain.Identity.Application;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Domain.Security;
using MovieCaptain.Identity.Infrastructure.Authorization;
using MovieCaptain.Identity.Infrastructure.Consumers;
using MovieCaptain.Identity.Infrastructure.Persistence;

namespace MovieCaptain.Identity;

public static class ModuleActivator
{
	public static void ActivateIdentityModule(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddOptions<JwtOptions>();
		services.TryAddTransient<ITokenService, TokenService>();
		services.Configure<SMTPOptions>(configuration.GetSection("EmailSettings"));

		services
			.AddIdentity<Participant, IdentityRole<Guid>>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 6;
				options.Password.RequireNonAlphanumeric = false;
				options.Password.RequireUppercase = true;
				options.Password.RequireLowercase = true;
			})
			.AddEntityFrameworkStores<ParticipantsContext>()
			.AddDefaultTokenProviders();

		services.AddDbContext<ParticipantsContext>(opt =>
		{
			opt.UseNpgsql(configuration.GetConnectionString("identity"));
		});

		services.AddScoped<DbContext>(provider =>
		{
			DbContextOptions<ParticipantsContext> options = provider.GetRequiredService<DbContextOptions<ParticipantsContext>>();

			return Activator.CreateInstance(typeof(ParticipantsContext), options) as ParticipantsContext;
		});
		services.AppApplicationJwtAuth();
		services.AddSwaggerAuthProfile();
		services.AddMediatR(opt => opt.RegisterServicesFromAssemblies(typeof(RegisterParticipantCommand).Assembly));

		services
			.AddControllers()
			.PartManager
			.ApplicationParts
			.Add(new AssemblyPart(typeof(AuthController).Assembly));
	}

	public static async Task<IEnumerable<(string Module, string Name)>> MigrateIdentityModule(this IServiceProvider provider)
	{
		IEnumerable<string> appliedMigrations = await provider.ApplyMigrations<ParticipantsContext>();

		return appliedMigrations.Select(am => (Module: "Identity", Name: am));
	}

	public static void ConfigureIdentityConsumers(this IBusRegistrationConfigurator configurator)
	{
		configurator.AddConsumer<PasswordRecoveryEmailRequestedConsumer>();
	}
}