using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using MovieCaptain.Common;
using MovieCaptain.Common.Middlewares;
using MovieCaptain.Content;
using MovieCaptain.Content.API;
using MovieCaptain.Entry;
using MovieCaptain.Identity;
using MovieCaptain.Identity.API;
using MovieCaptain.Identity.Infrastructure.Authorization;
using MovieCaptain.Recommendations;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();

RabbitMqOptions rabbitMqOptions = builder.Configuration.GetSection("rabbitmq").Get<RabbitMqOptions>()
	?? throw new ArgumentException("rabbitmq configuration missing");


builder.Services.AddMassTransit(x =>
{
	x.UsingRabbitMq((context, cfg) =>
	{
		cfg.Host(rabbitMqOptions.Host, "/", h =>
		{
			h.Username(rabbitMqOptions.Username);
			h.Password(rabbitMqOptions.Password);
		});

		cfg.ConfigureEndpoints(context);
	});
	x.ConfigureIdentityConsumers();
	x.ConfigureContentConsumers();
	x.ConfigureRecommendationsConsumers();
});

builder.Services.ActivateIdentityModule(builder.Configuration);
builder.Services.ActivateContentModule(builder.Configuration);
builder.Services.ActivateRecommendationsModule(builder.Configuration);
builder.Services.AddSharedServices();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
	{
		options.SwaggerEndpoint("/swagger/v1/swagger.json", "MovieCaptain API v1");
		options.RoutePrefix = "swagger";
	}
);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ExecutionContextResolverMiddleware>();

app.MapControllers();

ILogger<Program> logger = app.Services.GetRequiredService<ILogger<Program>>();
IEnumerable<(string Module, string Migration)> identityMigrations = await app.Services.MigrateIdentityModule();
IEnumerable<(string Module, string Name)> contentMigrations = await app.Services.MigrateContentModule();
IEnumerable<(string Module, string Name)> recommendationsMigrations = await app.Services.MigrateRecommendationsModule();

await app.SeedRoles();

foreach ((string Module, string Name) migration in identityMigrations.Concat(contentMigrations).Concat(recommendationsMigrations))
{
	logger.LogInformation("Migration applied: [{ModuleName}].[{MigrationName}]", migration.Module, migration.Name);
}

app.Run();