using MediatR;

namespace MovieCaptain.Content.Application.Authors.Commands;

public class RemovePrivilegeCommand(Guid authorId) : IRequest
{
	public Guid AuthorId { get; } = authorId;
}