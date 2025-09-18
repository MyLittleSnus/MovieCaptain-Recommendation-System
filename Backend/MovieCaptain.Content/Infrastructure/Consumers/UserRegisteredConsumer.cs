using MassTransit;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using MovieCaptain.Content.Domain;
using MovieCaptain.Content.Infrastructure.Persistence;
using MovieCaptain.Identity.Exchange.Messages;

namespace MovieCaptain.Content.Infrastructure.Consumers;

public class UserRegisteredConsumer : IConsumer<UserRegisteredMessage>
{
	private readonly ContentDbContext _dbContext;
	private readonly ILogger<UserRegisteredConsumer> _logger;

	public UserRegisteredConsumer(ContentDbContext dbContext, ILogger<UserRegisteredConsumer> logger)
	{
		_dbContext = dbContext;
		_logger = logger;
	}

	public async Task Consume(ConsumeContext<UserRegisteredMessage> context)
	{
		if (await _dbContext.Authors.AnyAsync(a => a.Id == context.Message.Identity.Id) is false)
		{
			EntityEntry<Author> added =_dbContext.Authors.Add(new Author(
				participantId: context.Message.Identity.Id,
				name: context.Message.Identity.Name,
				surname: context.Message.Identity.LastName,
				bio: string.Empty));

			await _dbContext.SaveChangesAsync();

			Author newAuthor = added.Entity;

			_logger.LogInformation("Author {AuthorName} projection has been registered", newAuthor.FullName);
		}
	}
}