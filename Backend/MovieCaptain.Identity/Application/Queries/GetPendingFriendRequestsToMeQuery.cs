using MediatR;
using MovieCaptain.Identity.Domain;

namespace MovieCaptain.Identity.Application.Queries;

public class GetPendingFriendRequestsToMeQuery : IRequest<IEnumerable<FriendRequest>>;