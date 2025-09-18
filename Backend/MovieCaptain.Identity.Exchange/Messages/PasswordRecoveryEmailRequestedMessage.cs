namespace MovieCaptain.Identity.Exchange.Messages;

public class PasswordRecoveryEmailRequestedMessage(string email, string resetToken)
{
	public string Email { get; set; } = email;
	public string ResetToken { get; set; } = resetToken;
}