using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MovieCaptain.Common.Infrastructure.Options;

namespace MovieCaptain.Common.Infrastructure;

public class GmailEmailProvider(IOptions<SMTPOptions> smtpOptions) : IEmailProvider
{
	private readonly SMTPOptions _smtpOptions = smtpOptions.Value;

	public async Task SendEmailAsync(MailboxAddress to, TextPart content, string subject)
	{
		using SmtpClient smtpClient = new();

		MimeMessage emailMessage = new();
		emailMessage.To.Add(to);
		emailMessage.Subject = subject;
		emailMessage.Body = content;
		emailMessage.Sender = MailboxAddress.Parse(_smtpOptions.SenderEmail);

		try
		{
			await smtpClient.ConnectAsync(_smtpOptions.SmtpServer, _smtpOptions.Port, SecureSocketOptions.StartTls);
			await smtpClient.AuthenticateAsync(_smtpOptions.SenderEmail, _smtpOptions.AppPassword);
			await smtpClient.SendAsync(emailMessage);
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Failed to send email: {ex.Message}");
			throw;
		}
		finally
		{
			await smtpClient.DisconnectAsync(true);
			smtpClient.Dispose();
		}
	}
}