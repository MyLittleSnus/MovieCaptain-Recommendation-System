using MediatR;

using MovieCaptain.Identity.Domain;

namespace MovieCaptain.Identity.Application.Queries;

public class GetFriendsListQuery : IRequest<IEnumerable<Participant>>;