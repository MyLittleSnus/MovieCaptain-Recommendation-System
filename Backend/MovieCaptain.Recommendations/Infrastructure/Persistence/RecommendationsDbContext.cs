using Microsoft.EntityFrameworkCore;

using MovieCaptain.Recommendations.Domain;

namespace MovieCaptain.Recommendations.Infrastructure.Persistence;

public class RecommendationsDbContext : DbContext
{
	public DbSet<Movie> Movies { get; init; }

	public DbSet<Viewer> Viewers { get; init; }

	public DbSet<FriendRelationship> FriendRelationships { get; init; }

	public RecommendationsDbContext(DbContextOptions<RecommendationsDbContext> options)
		: base(options) { }

	public RecommendationsDbContext() { }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.HasDefaultSchema("recommendations");

		modelBuilder.Entity<Viewer>()
			.HasMany(v => v.Preferences)
			.WithMany()
			.UsingEntity<Dictionary<string, object>>("ViewersPreferences");

		modelBuilder.Entity<Viewer>()
			.HasMany(v => v.Friends)
			.WithMany()
			.UsingEntity<FriendRelationship>(
				j => j
					.HasOne(r => r.Friend)
					.WithMany()
					.HasForeignKey(r => r.FriendId),
				j => j
					.HasOne(r => r.Viewer)
					.WithMany()
					.HasForeignKey(r => r.ViewerId));


		base.OnModelCreating(modelBuilder);
	}
}