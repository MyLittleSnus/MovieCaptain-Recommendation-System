using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MovieCaptain.Content.Infrastructure.Persistence;

public class ContentDbContextFactory : IDesignTimeDbContextFactory<ContentDbContext>
{
	public ContentDbContext CreateDbContext(string[] args)
	{
		// Build configuration
		IConfigurationRoot configuration = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory()) // Current directory of the executing assembly
			.AddJsonFile("appsettings.Development.json") // Use development settings
			.Build();

		DbContextOptionsBuilder<ContentDbContext> optionsBuilder = new();
		optionsBuilder.UseNpgsql(configuration.GetConnectionString("content"));

		return new ContentDbContext(optionsBuilder.Options);
	}
}