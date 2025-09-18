using Microsoft.AspNetCore.Identity;

namespace MovieCaptain.Entry;

public static class AppExtensions
{
	public static async Task SeedRoles(this WebApplication app)
	{
		using IServiceScope scope = app.Services.CreateScope();
		RoleManager<IdentityRole<Guid>> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

		string[] roles = ["Casual", "Admin"];

		foreach (string role in roles)
		{
			if (!await roleManager.RoleExistsAsync(role))
			{
				await roleManager.CreateAsync(new IdentityRole<Guid>(role));
			}
		}
	}
}