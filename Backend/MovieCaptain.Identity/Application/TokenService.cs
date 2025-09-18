using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Domain.Security;

namespace MovieCaptain.Identity.Application;

public class TokenService : ITokenService
{
	private readonly JwtOptions _settings;

	public TokenService(IOptions<JwtOptions> settings)
	{
		_settings = settings.Value;
	}

	public string GenerateAccessToken(Participant user, string role)
	{
		SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(_settings.Secret));
		SigningCredentials credentials = new(key, SecurityAlgorithms.HmacSha256);
		Claim[] claims =
		[
			new(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new(ClaimTypes.Email, user.Email ?? string.Empty),
			new(ClaimTypes.Name, user.FullName),
			new(ClaimTypes.SerialNumber, Guid.NewGuid().ToString()),
			new(ClaimTypes.Role, role.ToLowerInvariant())
		];

		JwtSecurityToken token = new(
			issuer: _settings.Issuer,
			audience: _settings.Audience,
			notBefore: DateTime.UtcNow,
			claims: claims,
			expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpirationMinutes),
			signingCredentials: credentials
		);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}

	public string GenerateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}