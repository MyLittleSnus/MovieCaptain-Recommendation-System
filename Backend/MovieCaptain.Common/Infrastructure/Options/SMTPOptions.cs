namespace MovieCaptain.Common.Infrastructure.Options;

public class SMTPOptions
{
	public string SmtpServer { get; set; }
	public int Port { get; set; }
	public string SenderEmail { get; set; }
	public string AppPassword { get; set; }
}