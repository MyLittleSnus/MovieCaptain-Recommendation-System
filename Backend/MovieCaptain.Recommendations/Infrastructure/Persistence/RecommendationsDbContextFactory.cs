using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MovieCaptain.Recommendations.Infrastructure.Persistence;

public class RecommendationsDbContextFactory : IDesignTimeDbContextFactory<RecommendationsDbContext>
{
	public RecommendationsDbContext CreateDbContext(string[] args)
	{
		// Build configuration
		IConfigurationRoot configuration = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.Development.json")
			.Build();

		DbContextOptionsBuilder<RecommendationsDbContext> optionsBuilder = new();
		optionsBuilder.UseNpgsql(configuration.GetConnectionString("recommendations"));

		return new RecommendationsDbContext(optionsBuilder.Options);
	}
}