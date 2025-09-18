using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using MovieCaptain.Content.Application.Authors.Commands;
using MovieCaptain.Content.Application.Exceptions;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;

namespace MovieCaptain.Content.Application.Authors.Handlers;

public class GrantPrivilegeCommandHandler : IRequestHandler<GrantPrivilegeCommand>
{
	private readonly ILogger<GrantPrivilegeCommandHandler> _logger;
	private readonly ContentDbContext _dbContext;

	public GrantPrivilegeCommandHandler(ILogger<GrantPrivilegeCommandHandler> logger, ContentDbContext dbContext)
	{
		_logger = logger;
		_dbContext = dbContext;
	}


	public async Task Handle(GrantPrivilegeCommand request, CancellationToken cancellationToken)
	{
		Guid authorId = request.AuthorId;
		Author author = await _dbContext.Authors
			.FirstOrDefaultAsync(a => a.Id == authorId, cancellationToken: cancellationToken) ?? throw new AuthorNotFoundException(authorId);

		author.HasAdminPrivilege = true;

		_dbContext.Update(author);

		try
		{
			await _dbContext.SaveChangesAsync(cancellationToken);
			_logger.LogInformation("Admin privilege has been granted to {AuthorName}", author.FullName);
		}
		catch(Exception ex)
		{
			_logger.LogError(ex, "An error occured while granting admin privilege for author {AuthorName}", author.FullName);
		}
	}
}