using System.Text;

namespace MovieCaptain.Identity.Infrastructure;

public static class PasswordGenerator
{
	private static readonly Random _random = new();

	public static string GenerateSecurePassword(int length = 12)
	{
		if (length < 6)
			throw new ArgumentException("Password length must be at least 6 characters.", nameof(length));

		const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
		const string lower = "abcdefghijklmnopqrstuvwxyz";
		const string digits = "0123456789";
		const string special = "!@#$%^&*()-_=+[]{}|;:,.<>?";
		const string all = upper + lower + digits + special;

		StringBuilder password = new StringBuilder();

		password.Append(upper[_random.Next(upper.Length)]);
		password.Append(lower[_random.Next(lower.Length)]);
		password.Append(digits[_random.Next(digits.Length)]);
		password.Append(special[_random.Next(special.Length)]);

		for (int i = password.Length; i < length; i++)
		{
			password.Append(all[_random.Next(all.Length)]);
		}

		return new string(password.ToString().OrderBy(_ => _random.Next()).ToArray());
	}
}