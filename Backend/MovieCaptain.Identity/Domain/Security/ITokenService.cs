namespace MovieCaptain.Identity.Domain.Security;

public interface ITokenService
{
	string GenerateAccessToken(Participant user, string role);
	string GenerateRefreshToken();
}