using MimeKit;

namespace MovieCaptain.Common.Infrastructure;

public interface IEmailProvider
{
	public Task SendEmailAsync(MailboxAddress to, TextPart content, string subject);
}