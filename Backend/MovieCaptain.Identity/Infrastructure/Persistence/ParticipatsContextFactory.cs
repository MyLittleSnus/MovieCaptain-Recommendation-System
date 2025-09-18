using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MovieCaptain.Identity.Infrastructure.Persistence;

public class ParticipantsContextFactory : IDesignTimeDbContextFactory<ParticipantsContext>
{
	public ParticipantsContext CreateDbContext(string[] args)
	{
		IConfigurationRoot configuration = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.Development.json")
			.Build();

		DbContextOptionsBuilder<ParticipantsContext> optionsBuilder = new();

		optionsBuilder.UseNpgsql(configuration.GetConnectionString("identity"));

		return new ParticipantsContext(optionsBuilder.Options, null!);
	}
}