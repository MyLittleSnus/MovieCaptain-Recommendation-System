using MediatR;

using MovieCaptain.Identity.Domain;

namespace MovieCaptain.Identity.Application.Queries;

public class GetFriendRequestsQuery(Guid identityId) : IRequest<IEnumerable<FriendRequest>>
{
	public Guid IdentityId { get; set; } = identityId;
}