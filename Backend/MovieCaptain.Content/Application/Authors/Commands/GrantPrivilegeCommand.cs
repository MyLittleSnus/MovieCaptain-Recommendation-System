using MediatR;

namespace MovieCaptain.Content.Application.Authors.Commands;

public class GrantPrivilegeCommand(Guid authorId) : IRequest
{
	public Guid AuthorId { get; } = authorId;
}