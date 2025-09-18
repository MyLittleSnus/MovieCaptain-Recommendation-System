using MediatR;
using Microsoft.AspNetCore.Identity;

namespace MovieCaptain.Identity.Application.Commands;

public class RegisterParticipantCommand(string email, string password, string name, string surname) : IRequest<IdentityResult>
{
	public string Email { get; } = email;
	public string Password { get; } = password;
	public string Name { get; } = name;
	public string Surname { get; } = surname;
}