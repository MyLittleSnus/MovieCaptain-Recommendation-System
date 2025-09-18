namespace MovieCaptain.Identity.Application;

public class JwtOptions
{
	public string Secret { get; set; } = "376AD097AB334861BFDE5E101656FF04";
	public string Issuer { get; set; } = "MovieCaptain";
	public string Audience { get; set; } = "MovieCaptainUsers";
	public int AccessTokenExpirationMinutes { get; set; } = 15;
	public int RefreshTokenExpirationDays { get; set; } = 7;
}