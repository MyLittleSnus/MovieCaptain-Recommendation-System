using MediatR;
using Microsoft.EntityFrameworkCore;

using MovieCaptain.Identity.Application.Queries;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Infrastructure.Persistence;

namespace MovieCaptain.Identity.Application.Handlers;

public class FindUserQueryHandler : IRequestHandler<FindUserQuery, Participant?>
{
	private readonly ParticipantsContext _context;

	public FindUserQueryHandler(ParticipantsContext context)
	{
		_context = context;
	}

	public async Task<Participant?> Handle(FindUserQuery request, CancellationToken cancellationToken)
	{
		Participant? participant = await _context.Participants.FirstOrDefaultAsync(p =>
			EF.Functions.Like(p.Name + " " + p.Surname, request.Value) ||
			EF.Functions.Like(p.Name, request.Value) ||
			EF.Functions.Like(p.Surname, request.Value) ||
			EF.Functions.Like(p.Email, request.Value) ||
			EF.Functions.Like(p.UserName, request.Value), cancellationToken: cancellationToken);

		return participant;
	}
}