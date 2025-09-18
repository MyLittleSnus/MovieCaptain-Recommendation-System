using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MovieCaptain.Identity.Application;
using MovieCaptain.Identity.Exchange;
using MovieCaptain.Identity.Infrastructure.Authorization;

namespace MovieCaptain.Identity;

public static class AuthExtensions
{
	/// <summary>
	/// Configures Swagger to include authorization support using JWT token security.
	/// </summary>
	/// <param name="services"></param>
	public static void AddSwaggerAuthProfile(this IServiceCollection services)
	{
		services.AddEndpointsApiExplorer();
		services.AddSwaggerGen(options =>
		{
			options.SwaggerDoc("v1", new OpenApiInfo
			{
				Title = "MovieCaptain Identity API",
				Version = "v1"
			});

			// Define the security scheme
			OpenApiSecurityScheme jwtSecurityScheme = new()
			{
				Scheme = "bearer",
				BearerFormat = "JWT",
				Name = "Authorization",
				In = ParameterLocation.Header,
				Type = SecuritySchemeType.Http,
				Description = "Enter your JWT token here (e.g., Bearer <token>)",
				Reference = new OpenApiReference
				{
					Id = JwtBearerDefaults.AuthenticationScheme,
					Type = ReferenceType.SecurityScheme,
				}
			};

			// Add the security scheme to Swagger
			options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, jwtSecurityScheme);

			// Add security requirement to use the defined scheme
			options.AddSecurityRequirement(new OpenApiSecurityRequirement
			{
				{
					jwtSecurityScheme, []
				}
			});
		});
	}

	/// <summary>
	/// Configures JWT authentication for the application by setting up the authentication schemes and token validation parameters.
	/// </summary>
	/// <param name="services"></param>
	public static void AppApplicationJwtAuth(this IServiceCollection services)
	{
		JwtOptions jwtSettings = new();
		byte[] signingKey = Encoding.UTF8.GetBytes(jwtSettings.Secret);
		services
			.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = false,
					ValidateAudience = false,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = jwtSettings.Issuer,
					ValidAudience = jwtSettings.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(signingKey),
				};
			});
		services.AddAuthorizationBuilder()
			.SetDefaultPolicy(
				new AuthorizationPolicyBuilder()
					.RequireAuthenticatedUser()
					.Build())
			.AddPolicy(
				KnownAuthorizationPolicies.AdminAccessOnly,
				policy =>
				{
					policy.Requirements.Add(new AdminAccessRequirement());
				});

		services.AddSingleton<IAuthorizationHandler, AdminAccessHandler>();
		services.AddSingleton<IAuthorizationMiddlewareResultHandler, AdminPolicyAuthorizationHandler>();
	}
}