using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCaptain.Content.Application.Authors.Commands;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Authors.Handlers;

public class RemovePrivilegeCommandHandler : IRequestHandler<RemovePrivilegeCommand>
{
	private readonly ILogger<RemovePrivilegeCommandHandler> _logger;
	private readonly ContentDbContext _dbContext;

	public RemovePrivilegeCommandHandler(ILogger<RemovePrivilegeCommandHandler> logger, ContentDbContext dbContext)
	{
		_logger = logger;
		_dbContext = dbContext;
	}

	public async Task Handle(RemovePrivilegeCommand request, CancellationToken cancellationToken)
	{
		Guid authorId = request.AuthorId;
		Author author = await _dbContext.Authors
			.FirstOrDefaultAsync(a => a.Id == authorId, cancellationToken: cancellationToken) ?? throw new AuthorNotFoundException(authorId);

		author.HasAdminPrivilege = false;

		_dbContext.Update(author);

		try
		{
			await _dbContext.SaveChangesAsync(cancellationToken);
			_logger.LogInformation("Admin privilege has been removed from {AuthorName}", author.FullName);
		}
		catch(Exception ex)
		{
			_logger.LogError(ex, "An error occured while removing admin privilege for author {AuthorName}", author.FullName);
		}
	}
}