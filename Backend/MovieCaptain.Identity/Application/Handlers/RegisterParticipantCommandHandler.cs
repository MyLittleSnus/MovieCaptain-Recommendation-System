using MassTransit;

using MediatR;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Exchange;
using MovieCaptain.Identity.Exchange.Messages;
using MovieCaptain.Identity.Exchange.Models;

namespace MovieCaptain.Identity.Application.Handlers;

public class RegisterParticipantCommandHandler : IRequestHandler<RegisterParticipantCommand, IdentityResult>
{
	private readonly UserManager<Participant> _userManager;
	private readonly IPublishEndpoint _publishEndpoint;
	private readonly ILogger<RegisterParticipantCommandHandler> _logger;

	public RegisterParticipantCommandHandler(
		UserManager<Participant> userManager,
		IPublishEndpoint publishEndpoint,
		ILogger<RegisterParticipantCommandHandler> logger,
		RoleManager<IdentityRole<Guid>> roleManager)
	{
		_userManager = userManager;
		_publishEndpoint = publishEndpoint;
		_logger = logger;
	}

	public async Task<IdentityResult> Handle(RegisterParticipantCommand request, CancellationToken cancellationToken)
	{
		if (await _userManager.FindByEmailAsync(request.Email) != null)
			throw new InvalidOperationException("Email already in use");

		Participant user = new()
		{
			Email = request.Email,
			UserName = request.Email,
			Name = request.Name,
			Surname = request.Surname
		};
		IdentityResult result = await _userManager.CreateAsync(user, request.Password);

		await _userManager.AddToRoleAsync(user, KnownIdentityRoles.Casual);

		if (!result.Succeeded) return result;

		_logger.LogInformation("User {Email} {FullName} has been registered", user.Email, user.FullName);

		await _publishEndpoint.Publish(new UserRegisteredMessage(new IdentityDTO
		{
			Id = user.Id,
			Name = user.Name,
			LastName = user.Surname
		}), cancellationToken);

		return result;
	}
}