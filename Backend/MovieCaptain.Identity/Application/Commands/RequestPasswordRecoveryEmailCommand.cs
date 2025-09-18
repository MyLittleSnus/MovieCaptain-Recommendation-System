using MediatR;

namespace MovieCaptain.Identity.Application.Commands;

public class RequestPasswordRecoveryEmailCommand(string email, string resetToken) : IRequest
{
	public string Email { get; } = email;
	public string ResetToken { get; } = resetToken;
}