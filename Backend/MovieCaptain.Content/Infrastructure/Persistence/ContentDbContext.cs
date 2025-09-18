using System.Text.Json;

using Microsoft.EntityFrameworkCore;

using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Domain.Commentaries;
using MovieCaptain.Content.Domain.Reactions;

namespace MovieCaptain.Content.Infrastructure.Persistence;

public class ContentDbContext : DbContext
{
	public ContentDbContext(DbContextOptions<ContentDbContext> options)
		: base(options) { }

	public ContentDbContext() { }

	public DbSet<Reaction> Reactions { get; init; }
	public DbSet<ReviewReaction> ReviewReactions { get; init; }
	public DbSet<CommentReaction> CommentReactions { get; init; }
	public DbSet<Genre> Genres { get; init; }
	public DbSet<Movie> Movies { get; init; }
	public DbSet<Author> Authors { get; init; }
	public DbSet<ReviewCommentary> ReviewCommentaries { get; init; }
	public DbSet<MovieCommentary> MovieCommentaries { get; init; }
	public DbSet<Commentary> Commentaries { get; init; }
	public DbSet<Tag> Tags { get; init; }

	public DbSet<Review> Reviews { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.HasDefaultSchema("content");

		modelBuilder.Entity<Movie>()
			.Property(m => m.Actors)
			.HasConversion(
				v => JsonSerializer.Serialize(v, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull }),
				v => JsonSerializer.Deserialize<List<string>>(v, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull })
			)
			.HasColumnType("json");
		modelBuilder.Entity<Movie>()
			.HasOne(m => m.CreatedBy)
			.WithMany(a => a.CreatedMovies)
			.HasForeignKey(m => m.AuthorId);
		modelBuilder.Entity<Movie>()
			.HasOne(m => m.ModifiedBy)
			.WithMany()
			.HasForeignKey(a => a.ModifierId);
		modelBuilder.Entity<Movie>()
			.HasMany(m => m.Tags)
			.WithMany()
			.UsingEntity<Dictionary<string, object>>(
				"MovieTags",
				j => j.HasOne<Tag>().WithMany().HasForeignKey("TagId"),
				j => j.HasOne<Movie>().WithMany().HasForeignKey("MovieId")
			);
		modelBuilder.Entity<Movie>().Navigation(m => m.Genres).AutoInclude();
		modelBuilder.Entity<Movie>().Navigation(m => m.Tags).AutoInclude();
		modelBuilder.Entity<Reaction>(entity =>
		{
			entity.HasKey(r => r.Id);
			entity.UseTptMappingStrategy();
		});
		modelBuilder.Entity<ReviewReaction>(reaction =>
		{
			reaction.HasOne(r => r.Target).WithMany(t => t.Reactions).HasForeignKey(r => r.TargetId);
		});
		modelBuilder.Entity<CommentReaction>(reaction =>
		{
			reaction.HasOne(r => r.Target).WithMany(t => t.Reactions).HasForeignKey(r => r.TargetId);
		});

		modelBuilder.Entity<Commentary>(comment =>
		{
			comment.HasKey(c => c.Id);
			comment.UseTptMappingStrategy();
			// comment
			// 	.HasMany(r => r.Reactions)
			// 	.WithOne(r => r.Target)
			// 	.HasForeignKey(r => r.TargetId);
			comment.Navigation(c => c.Reactions).AutoInclude();
		});
		modelBuilder.Entity<Genre>(entity => { entity.HasKey(g => g.Id); });
		modelBuilder.Entity<Review>(review =>
		{
			review.HasKey(r => r.Id);
			// review
			// 	.HasMany(r => r.Reactions)
			// 	.WithOne(r => r.Review)
			// 	.HasForeignKey(r => r.ReviewId);
			review.Navigation(r => r.Reactions).AutoInclude();
		});

		base.OnModelCreating(modelBuilder);
	}
}