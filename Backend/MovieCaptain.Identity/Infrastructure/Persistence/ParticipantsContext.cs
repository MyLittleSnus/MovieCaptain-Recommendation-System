using MassTransit;

using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Exchange.Messages;

namespace MovieCaptain.Identity.Infrastructure.Persistence;

public class ParticipantsContext : IdentityDbContext<Participant, IdentityRole<Guid>, Guid>
{
	private readonly IPublishEndpoint _publishEndpoint;

	public ParticipantsContext()
	{
	}

	public ParticipantsContext(
		DbContextOptions<ParticipantsContext> options,
		IPublishEndpoint publishEndpoint) : base(options)
	{
	}

	public virtual DbSet<Participant> Participants { get; set; }
	public virtual DbSet<FriendRequest> FriendRequests { get; set; }

	protected override void OnModelCreating(ModelBuilder builder)
	{
		builder.HasDefaultSchema("identity");

		builder.Entity<Participant>()
			.HasMany(p => p.Friends)
			.WithMany()
			.UsingEntity<Dictionary<string, object>>(
				"FriendRelations",
				x => x.HasOne<Participant>()
					.WithMany()
					.HasForeignKey("FriendId")
					.OnDelete(DeleteBehavior.Cascade),
				x => x.HasOne<Participant>()
					.WithMany()
					.HasForeignKey("ParticipantId")
					.OnDelete(DeleteBehavior.Cascade),
				x =>
				{
					x.ToTable("Friends");
					x.HasKey("ParticipantId", "FriendId");
				}
			);

		builder.Entity<FriendRequest>()
			.HasOne(fr => fr.From)
			.WithMany(p => p.SentFriendRequests)
			.HasForeignKey(fr => fr.FromId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Entity<FriendRequest>()
			.HasOne(fr => fr.To)
			.WithMany(p => p.ReceivedFriendRequests)
			.HasForeignKey(fr => fr.ToId)
			.OnDelete(DeleteBehavior.Restrict);


		base.OnModelCreating(builder);
	}


	public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
	{
		List<EntityEntry<IdentityUserRole<Guid>>> roleChanges = ChangeTracker.Entries<IdentityUserRole<Guid>>()
			.Where(entry => entry.State is EntityState.Added or EntityState.Deleted)
			.ToList();

		foreach (EntityEntry<IdentityUserRole<Guid>> change in roleChanges)
		{
			switch (change.State)
			{
				case EntityState.Added:
				{
					Guid userId = change.Entity.UserId;
					Guid roleId = change.Entity.RoleId;
					string? roleName = await Roles
						.Where(r => r.Id == roleId)
						.Select(r => r.Name)
						.FirstOrDefaultAsync(cancellationToken);

					if (roleName?.ToLower() == "admin")
					{
						GrantPrivilegeMessage grantPrivilegeMessage = new GrantPrivilegeMessage(userId, roleName);
						await _publishEndpoint.Publish(grantPrivilegeMessage, cancellationToken);
					}

					break;
				}
				case EntityState.Deleted:
				{
					Guid userId = change.Entity.UserId;
					Guid roleId = change.Entity.RoleId;
					string? roleName = await Roles
						.Where(r => r.Id == roleId)
						.Select(r => r.Name)
						.FirstOrDefaultAsync(cancellationToken);

					if (roleName?.ToLower() == "admin")
					{
						RemovePrivilegeMessage removePrivilegeMessage = new(userId, roleName);
						await _publishEndpoint.Publish(removePrivilegeMessage, cancellationToken);
					}

					break;
				}
			}
		}

		return await base.SaveChangesAsync(cancellationToken);
	}
}